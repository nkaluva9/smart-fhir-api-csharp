using Microsoft.EntityFrameworkCore;
using OpenIddict.Abstractions;
using SmartFhir.Authorization.Config;
using SmartFhir.Authorization.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AuthDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.UseOpenIddict();
});

builder.Services.AddOpenIddict()
    .AddCore(options =>
    {
        options.UseEntityFrameworkCore()
               .UseDbContext<AuthDbContext>();
    })
    .AddServer(options =>
    {
        options.SetAuthorizationEndpointUris("/connect/authorize")
               .SetTokenEndpointUris("/connect/token");

        options.RegisterScopes(AuthorizationConfig.GetAllScopes().ToArray());

        options.AllowClientCredentialsFlow()
               .AllowAuthorizationCodeFlow()
               .RequireProofKeyForCodeExchange();

        options.AddDevelopmentEncryptionCertificate()
               .AddDevelopmentSigningCertificate();

        options.UseAspNetCore()
               .EnableAuthorizationEndpointPassthrough()
               .EnableTokenEndpointPassthrough();
    })
    .AddValidation(options =>
    {
        options.UseLocalServer();
        options.UseAspNetCore();
    });

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
    
    // For development: ensure database exists. In production, use proper migrations.
    if (app.Environment.IsDevelopment())
    {
        await context.Database.EnsureCreatedAsync();
    }

    var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
    
    // Register test client only in development
    if (app.Environment.IsDevelopment() && 
        await manager.FindByClientIdAsync(AuthorizationConfig.TestClient.ClientId) == null)
    {
        await manager.CreateAsync(new OpenIddictApplicationDescriptor
        {
            ClientId = AuthorizationConfig.TestClient.ClientId,
            ClientSecret = AuthorizationConfig.TestClient.ClientSecret,
            DisplayName = "Postman Test Client",
            Permissions =
            {
                OpenIddictConstants.Permissions.Endpoints.Authorization,
                OpenIddictConstants.Permissions.Endpoints.Token,
                OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                OpenIddictConstants.Permissions.ResponseTypes.Code,
                OpenIddictConstants.Permissions.Prefixes.Scope + AuthorizationConfig.SmartScopes.OpenId,
                OpenIddictConstants.Permissions.Prefixes.Scope + AuthorizationConfig.SmartScopes.FhirUser,
                OpenIddictConstants.Permissions.Prefixes.Scope + AuthorizationConfig.SmartScopes.PatientRead,
                OpenIddictConstants.Permissions.Prefixes.Scope + AuthorizationConfig.SmartScopes.PatientWrite,
                OpenIddictConstants.Permissions.Prefixes.Scope + AuthorizationConfig.SmartScopes.SystemAll
            },
            RedirectUris =
            {
                new Uri(AuthorizationConfig.TestClient.RedirectUri)
            }
        });
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
