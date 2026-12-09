using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Solemate.Web.Services;
using Xunit;

public sealed class IsolatedDatabaseTheory : TheoryAttribute
{
    public IsolatedDatabaseTheory()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SOLEMATE_QA_INSTANCE")))
            Skip = "Set SOLEMATE_QA_INSTANCE to a disposable, initialized SolemateQA_ instance to run this test.";
    }
}

public class LiveWorkflowTests
{
    [IsolatedDatabaseTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task InspectedPurchaseFulfillsTheBranchOrOpensAnAccurateReplacementRequest(bool closeShort)
    {
        string instance = Environment.GetEnvironmentVariable("SOLEMATE_QA_INSTANCE")!;
        Assert.Matches("^SolemateQA_[a-zA-Z0-9_]+$", instance);
        var connectionString = new SqlConnectionStringBuilder
        {
            DataSource = @"(localdb)\" + instance,
            InitialCatalog = "SolemateKicksDB",
            IntegratedSecurity = true,
            TrustServerCertificate = true
        }.ConnectionString;
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Solemate"] = connectionString
        }).Build();
        var db = new Database(config);
        string unique = Guid.NewGuid().ToString("N")[..10];
        string password = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        string legacy = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
        await using var sql = new SqlConnection(connectionString);
        await sql.OpenAsync();
        async Task<Actor> Account(string role)
        {
            string username = "test_" + role + unique;
            // Test-fixture setup. The desktop schema has no user administration procedure.
            await sql.ExecuteAsync("""
                INSERT dbo.AppUsers (Username,PasswordHash,FullName,Role,Branch)
                VALUES (@username,@legacy,@username,@role,@branch)
                """, new { username, legacy, role, branch = "Verification " + unique });
            var principal = await new AccountService(db).Login(username, password);
            Assert.NotNull(principal);
            Assert.StartsWith("PBKDF2$10000$", await sql.QuerySingleAsync<string>(
                "SELECT PasswordHash FROM dbo.AppUsers WHERE Username=@username", new { username }));
            return new Actor(new FixedContext(principal));
        }
        var cashier = await Account(Roles.Cashier);
        var manager = await Account(Roles.Manager);
        var head = await Account(Roles.Head);
        var inv = new InventoryService(db, manager);
        int brand = await sql.QueryFirstAsync<int>("SELECT TOP (1) BrandId FROM dbo.Brands ORDER BY BrandId");
        string sku = "TEST-" + unique;
        await inv.Product(new ProductEdit { BrandId = brand, Sku = sku, ProductName = "Verification pair", Size = 9, Price = 100, OpeningStock = 2, ReorderLevel = 1 });
        int product = await sql.QuerySingleAsync<int>("SELECT ProductId FROM dbo.Products WHERE Sku=@sku", new { sku });
        var request = new RequisitionService(db, cashier);
        await request.Submit(null, [new CartItem { ProductId = product, Quantity = 5 }], unique);
        var row = Assert.Single(await request.List("Pending"));
        var review = new RequisitionService(db, head);
        var line = Assert.Single((await review.Details(row.RequisitionId)).Lines);
        await review.Review(row.RequisitionId, [new Decision { ItemId = line.RequisitionItemId, Status = "Approved" }]);
        var sales = new SalesService(db, cashier);
        var denied = await Assert.ThrowsAsync<SqlException>(() => sales.Sell([new CartItem { ProductId = product, Quantity = 1 }], unique));
        Assert.Equal(50206, denied.Number);
        Assert.Equal(0, await sql.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM dbo.SaleItems WHERE ProductId=@product", new { product }));
        var buying = new PurchasingService(db, head);
        var pr = (await buying.Requests()).Single(x => x.RequisitionId == row.RequisitionId);
        Assert.Equal(3, Assert.Single(await buying.Items(pr.PrId)).ShortQty);
        await buying.Budget(pr.PrId, true, null);
        var suppliers = new SupplierService(db, head);
        string name = "Test supplier " + unique;
        await suppliers.Save(0, name, null, null);
        var supplier = (await suppliers.Data(0)).Suppliers.Single(x => x.SupplierName == name);
        await suppliers.Price(supplier.SupplierId, product, 50, false);
        await buying.Create([pr.PrId], supplier.SupplierId, [new OrderQty { RequisitionItemId = line.RequisitionItemId, Quantity = 3 }]);
        var po = (await buying.Orders()).Single(x => x.Supplier == name);
        await buying.Send(po.PurchaseOrderId);
        var receiving = new DeliveryService(db, manager);
        var delivery = Assert.Single(await receiving.List("Expected", po.PoNo, null, null));
        var item = Assert.Single((await receiving.Detail(delivery.DeliveryId)).Items);
        if (closeShort)
        {
            await receiving.Receive(delivery.DeliveryId, "Expected",
                [new Inspection { ItemId = item.ItemId, Accepted = 1, Rejected = 1, Note = "Damaged" }], true, null);
            var closed = await receiving.Detail(delivery.DeliveryId);
            Assert.Equal("Short", closed.Header.Status);
            Assert.Equal(1, Assert.Single(closed.Reports).TotalAccepted);
            var replacement = Assert.Single(await buying.Requests(), x => x.RequisitionId == row.RequisitionId && x.Status == "Pending");
            var remaining = Assert.Single(await buying.Items(replacement.PrId));
            Assert.Equal(line.RequisitionItemId, remaining.RequisitionItemId);
            Assert.Equal(2, remaining.ShortQty);
            Assert.Equal(3, await sql.ExecuteScalarAsync<int>("SELECT ReservedQty FROM dbo.Products WHERE ProductId=@product", new { product }));
            return;
        }
        await receiving.Receive(delivery.DeliveryId, "Expected", [new Inspection { ItemId = item.ItemId, Accepted = 3 }], false, null);
        var fulfill = new Fulfillment(db, manager);
        var ready = (await fulfill.Queue()).Single(x => x.RequisitionId == row.RequisitionId);
        Assert.Equal(5, ready.ReadyToRelease);
        async Task<bool> Release()
        {
            try { await fulfill.Release(row.RequisitionId); return true; }
            catch (SqlException ex) when (ex.Number is 52002 or 52021 or 1205) { return false; }
        }
        var outcomes = await Task.WhenAll(Release(), Release());
        Assert.Single(outcomes, success => success);
        Assert.False(await Release());
        Assert.Contains(await request.List("Closed"), x => x.RequisitionId == row.RequisitionId);
        Assert.Equal(0, await sql.ExecuteScalarAsync<int>("SELECT StockQty FROM dbo.Products WHERE ProductId=@product", new { product }));
        Assert.Equal(1, await sql.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM dbo.StockMovements WHERE ProductId=@product AND Reason=@reason",
            new { product, reason = "Released " + row.RefNo }));
    }

    private sealed class FixedContext(ClaimsPrincipal principal) : IHttpContextAccessor
    {
        public HttpContext? HttpContext { get; set; } = new DefaultHttpContext { User = principal };
    }
}
