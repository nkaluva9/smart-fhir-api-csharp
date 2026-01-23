using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace SmartFhir.Authorization.Config;

public static class AuthorizationConfig
{
    public static class SmartScopes
    {
        public const string OpenId = Scopes.OpenId;
        public const string FhirUser = "fhirUser";
        public const string PatientRead = "patient/*.read";
        public const string PatientWrite = "patient/*.write";
        public const string SystemAll = "system/*.*";
    }

    public static IEnumerable<string> GetAllScopes()
    {
        return new[]
        {
            SmartScopes.OpenId,
            SmartScopes.FhirUser,
            SmartScopes.PatientRead,
            SmartScopes.PatientWrite,
            SmartScopes.SystemAll
        };
    }

    public static class TestClient
    {
        public const string ClientId = "postman-client";
        // NOTE: For production, use secure random values and store in secure configuration/key vault
        public const string ClientSecret = "secret"; // Development only
        public const string RedirectUri = "https://oauth.pstmn.io/v1/callback";
    }
}
