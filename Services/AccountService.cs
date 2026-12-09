using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Solemate.Web.Services;

public sealed class ForbiddenException : Exception { }
public sealed class MissingException : Exception { }
public sealed class RuleException(string message) : Exception(message) { }

public static class Roles
{
    public const string Cashier = "Cashier", Manager = "Manager", Head = "Head";
    public static readonly string[] All = [Cashier, Manager, Head];
}
public sealed class Actor(IHttpContextAccessor accessor)
{
    private ClaimsPrincipal User => accessor.HttpContext?.User ?? throw new ForbiddenException();
    public int Id => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) && id > 0 ? id : throw new ForbiddenException();
    public bool Is(string role) => User.IsInRole(role);
    public void Require(params string[] roles)
    {
        if (!User.Identity!.IsAuthenticated || !roles.Any(Is)) throw new ForbiddenException();
    }
}

public sealed record LoginRow(int UserId, string Username, string PasswordHash, string FullName, string Role, string Branch);
public static class Passwords
{
    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, 10000, HashAlgorithmName.SHA256, 32);
        return $"PBKDF2$10000${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}";
    }
    public static bool Verify(string password, string stored, out bool upgrade)
    {
        upgrade = false;
        try
        {
            if (stored.StartsWith("PBKDF2$", StringComparison.Ordinal))
            {
                var parts = stored.Split('$');
                if (parts.Length != 4 || !int.TryParse(parts[1], out int iterations) || iterations < 1) return false;
                var key = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(parts[2]), iterations, HashAlgorithmName.SHA256, 32);
                return CryptographicOperations.FixedTimeEquals(key, Convert.FromBase64String(parts[3]));
            }
            upgrade = stored.Length == 64 && CryptographicOperations.FixedTimeEquals(
                SHA256.HashData(Encoding.UTF8.GetBytes(password)), Convert.FromHexString(stored));
            return upgrade;
        }
        catch (FormatException) { return false; }
    }
}
public sealed class AccountService(Database db)
{
    public async Task<ClaimsPrincipal?> Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Length > 50 || string.IsNullOrEmpty(password)) return null;
        return await db.Write(async p =>
        {
            var row = await p.Find<LoginRow>("GetUserForLogin", new { Username = username.Trim() });
            if (row == null || !Roles.All.Contains(row.Role) || !Passwords.Verify(password, row.PasswordHash, out var upgrade)) return null;
            if (upgrade) await p.Exec("SetPasswordHash", new { row.UserId, PasswordHash = Passwords.Hash(password) });
            Claim[] claims = [new(ClaimTypes.NameIdentifier,row.UserId.ToString()),new(ClaimTypes.Name,row.FullName),
                new(ClaimTypes.Role,row.Role),new("username",row.Username),new("branch",row.Branch)];
            return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        });
    }
    public async Task<bool> StillValid(ClaimsPrincipal principal)
    {
        var username = principal.FindFirstValue("username");
        if (username == null) return false;
        var row = await db.Read(p => p.Find<LoginRow>("GetUserForLogin", new { Username = username }));
        return row != null && row.UserId.ToString() == principal.FindFirstValue(ClaimTypes.NameIdentifier)
            && principal.IsInRole(row.Role) && row.Branch == principal.FindFirstValue("branch");
    }
}
