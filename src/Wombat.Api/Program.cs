using Microsoft.EntityFrameworkCore;
using Wombat.Api.Endpoints;
using Wombat.Application;
using Wombat.Infrastructure;
using Wombat.Infrastructure.Http;
using Wombat.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMsfResponseRateLimiter();

// Every error answers with a problem-details body rather than an empty one. A fault is a 500 that names no exception;
// a refusal meant for a respondent is answered by the respond endpoint itself (MsfRespondEndpoint). (T202)
builder.Services.AddProblemDetails();

var app = builder.Build();

// Behind Caddy, as the Web host is: the client's address and scheme from X-Forwarded-For and -Proto, believed from the
// loopback proxy only, so the MSF respondent limits count the respondent, not Caddy (T287; LoopbackForwardedHeaders).
app.UseLoopbackForwardedHeaders();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseRateLimiter();

// Called here, after the forwarded headers, so the host does not add them itself at the head of the pipeline: there an
// authorization challenge (the fallback policy's, on /health) answered before the forwarded headers were read (T287).
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => "ok");
app.MapMsfRespondEndpoint();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.Run();

public partial class Program;
