using System.Security.Cryptography;
using System.Text;

namespace OnlinePetAdoption.Web.Adoptions;

// Reads Staff:Accounts:<staff ID> = <access code>. Without configured accounts nobody can sign in.
public sealed class StaffAccounts(IConfiguration configuration)
{
    public const string Role = "Staff";

    private readonly Dictionary<string, string> accounts = new(
        configuration.GetSection("Staff:Accounts").Get<Dictionary<string, string>>() ?? [],
        StringComparer.Ordinal);

    public bool IsValid(string staffId, string accessCode) =>
        accounts.TryGetValue(staffId, out var expected)
        && !string.IsNullOrWhiteSpace(expected)
        && CryptographicOperations.FixedTimeEquals(Hash(expected), Hash(accessCode));

    private static byte[] Hash(string value) => SHA256.HashData(Encoding.UTF8.GetBytes(value));
}
