using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ServicesTestFramework.WebAppTools.Authentication;

public class FakeToken
{
    private const string UserIdClaimKey = "UserId";
    private List<Claim> Claims { get; } = [];

    private FakeToken(Claim claim) => Claims.Add(claim);

    public static FakeToken WithClaim(Claim claim) => new FakeToken(claim);

    public static FakeToken WithClaim(string claimType, string claimValue) => new FakeToken(new Claim(claimType, claimValue));

    public static FakeToken WithClaim<T>(string claimType, T claimValue) => new FakeToken(new Claim(claimType, claimValue?.ToString() ?? string.Empty));

    public static FakeToken WithClaim(string claimType) => WithClaim(claimType, string.Empty);

    public static FakeToken WithJwtId(Guid id) => new FakeToken(new Claim(JwtRegisteredClaimNames.Sub, id.ToString()));

    public static FakeToken WithJwtId() => WithJwtId(Guid.NewGuid());

    public static FakeToken WithUserId(uint userId) => WithClaim(UserIdClaimKey, userId);

    public FakeToken AndClaim(Claim claim)
    {
        Claims.Add(claim);

        return this;
    }

    public FakeToken AndClaim(string claimType, string claimValue)
    {
        Claims.Add(new Claim(claimType, claimValue));

        return this;
    }

    public FakeToken AndClaim<T>(string claimType, T claimValue)
    {
        Claims.Add(new Claim(claimType, claimValue?.ToString() ?? string.Empty));

        return this;
    }

    public FakeToken AndClaim(string claimType) => AndClaim(claimType, string.Empty);

    public FakeToken AndJwtId(Guid id)
    {
        Claims.Add(new Claim(JwtRegisteredClaimNames.Sub, id.ToString()));

        return this;
    }

    public FakeToken AndJwtId() => AndJwtId(Guid.NewGuid());

    public FakeToken AndUserId(uint userId) => AndClaim(UserIdClaimKey, userId);

    public FakeToken And(Claim claim) => AndClaim(claim);

    public FakeToken And(string claimType) => AndClaim(claimType);

    public FakeToken And(string claimType, string claimValue) => AndClaim(claimType, claimValue);

    public FakeToken And<T>(string claimType, T claimValue) => AndClaim(claimType, claimValue);

    public static implicit operator Claim[](FakeToken token) => token.Claims.ToArray();

    public static implicit operator string(FakeToken token) => token.ToString();

    public override string ToString() => FromClaims(Claims.ToArray());

    public static string FromClaims(params Claim[] claims)
    {
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = TestJwtTokenOptions.Issuer,
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddYears(1),
            SigningCredentials = TestJwtTokenOptions.SigningCredentials
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);

        return $"{JwtBearerDefaults.AuthenticationScheme} {token}";
    }
}
