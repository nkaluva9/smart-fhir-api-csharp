# SmartFhir.Authorization

OAuth 2.0 Authorization Server implementing SMART on FHIR authorization framework using OpenIddict.

## Features

- **OAuth 2.0 & OpenID Connect**: Full implementation using OpenIddict 6.0
- **SMART on FHIR Support**: Standard SMART scopes for healthcare applications
- **Multiple Grant Types**: 
  - Authorization Code Flow (with PKCE required)
  - Client Credentials Flow
- **Automatic Endpoints**:
  - `/.well-known/openid-configuration` - OIDC Discovery
  - `/.well-known/jwks.json` - JSON Web Key Set
  - `/connect/authorize` - Authorization endpoint
  - `/connect/token` - Token endpoint

## SMART on FHIR Scopes

| Scope | Description |
|-------|-------------|
| `openid` | OpenID Connect authentication |
| `fhirUser` | User identity information |
| `patient/*.read` | Read access to patient resources |
| `patient/*.write` | Write access to patient resources |
| `system/*.*` | Full system-level access |

## Configuration

### Database Connection

Update `appsettings.json` with your PostgreSQL connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=smartfhir_auth;Username=postgres;Password=postgres"
  }
}
```

### Test Client (Development Only)

A test client is automatically registered in development mode:

- **Client ID**: `postman-client`
- **Client Secret**: `secret`
- **Redirect URI**: `https://oauth.pstmn.io/v1/callback`
- **Allowed Scopes**: All SMART scopes

## Getting Started

1. Ensure PostgreSQL is running
2. Update connection string in `appsettings.json`
3. Run the application:
   ```bash
   dotnet run
   ```
4. Access OIDC discovery: `https://localhost:7001/.well-known/openid-configuration`

## Testing with Postman

1. Configure OAuth 2.0 in Postman:
   - **Grant Type**: Authorization Code (with PKCE)
   - **Auth URL**: `https://localhost:7001/connect/authorize`
   - **Access Token URL**: `https://localhost:7001/connect/token`
   - **Client ID**: `postman-client`
   - **Client Secret**: `secret`
   - **Scope**: `openid fhirUser patient/*.read`

## Security Considerations

⚠️ **Development Mode**:
- Uses development certificates for signing
- Hardcoded test credentials
- Automatic database creation
- Test client with weak secret

🔒 **Production Requirements**:
- Replace with production certificates
- Implement proper user authentication
- Use database migrations
- Store secrets in Azure Key Vault
- Implement consent screens
- Add rate limiting
- Enable security headers

## Architecture

```
├── Config/
│   └── AuthorizationConfig.cs      # SMART scope and client definitions
├── Controllers/
│   └── AuthorizationController.cs  # OAuth endpoints handler
├── Data/
│   └── AuthDbContext.cs            # EF Core DbContext for OpenIddict
└── Program.cs                       # Application startup and configuration
```

## Dependencies

- OpenIddict.AspNetCore 6.0.0
- OpenIddict.EntityFrameworkCore 6.0.0
- Microsoft.EntityFrameworkCore 8.0.11
- Npgsql.EntityFrameworkCore.PostgreSQL 8.0.11

## References

- [SMART App Launch Framework](http://www.hl7.org/fhir/smart-app-launch/)
- [OpenIddict Documentation](https://documentation.openiddict.com/)
- [OAuth 2.0 RFC 6749](https://tools.ietf.org/html/rfc6749)
- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
