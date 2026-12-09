using System.Security.Cryptography;
using System.Text;
using Solemate.Web.Services;
using Xunit;

public class PasswordsTests
{
    [Fact]
    public void DesktopFormatsRoundTrip()
    {
        const string sample = "synthetic-test-pair";
        string legacy = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sample)));
        Assert.True(Passwords.Verify(sample, legacy, out bool upgrade));
        Assert.True(upgrade);
        string salted = Passwords.Hash(sample);
        Assert.StartsWith("PBKDF2$10000$", salted);
        Assert.Equal(16, Convert.FromBase64String(salted.Split('$')[2]).Length);
        Assert.Equal(32, Convert.FromBase64String(salted.Split('$')[3]).Length);
        Assert.True(Passwords.Verify(sample, salted, out upgrade));
        Assert.False(upgrade);
        Assert.False(Passwords.Verify("incorrect", salted, out _));
        Assert.NotEqual(salted, Passwords.Hash(sample));
    }
}
