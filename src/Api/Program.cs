using ContextTaxLab.Api.Authentication;
using ContextTaxLab.Api.Endpoints;
using ContextTaxLab.Api.Middleware;
using ContextTaxLab.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Validation is off in Development so the fixture host starts.
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateOnBuild = false;
    options.ValidateScopes = false;
});

var connectionString = builder.Configuration.GetConnectionString("Orders") ?? "Data Source=orders.db";

builder.Services.AddInfrastructure(connectionString);

builder.Services
    .AddAuthentication(FixtureAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, FixtureAuthenticationHandler>(
        FixtureAuthenticationHandler.SchemeName,
        _ => { });

builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseMiddleware<DomainExceptionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapOrderEndpoints();

app.Run();

public partial class Program
{
}
