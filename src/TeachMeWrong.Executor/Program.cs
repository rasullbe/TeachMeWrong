using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using TeachMeWrong.Executor;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile(
    Path.Combine(AppContext.BaseDirectory, "appsettings.Secrets.json"),
    optional: true,
    reloadOnChange: true);
builder.Configuration.AddJsonFile(
    Path.Combine(builder.Environment.ContentRootPath, "appsettings.Secrets.json"),
    optional: true,
    reloadOnChange: true);
builder.Configuration.AddEnvironmentVariables();

var options = ExecutorOptions.From(builder.Configuration);
if (string.IsNullOrWhiteSpace(options.SharedSecret) ||
    options.SharedSecret.Equals("CHANGE_ME", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException(
        "CodeExecutor:SharedSecret must be configured in CodeExecutor secrets or environment.");
}
builder.Services.AddSingleton(options);
builder.Services.AddSingleton<RuntimeRegistry>();
builder.Services.AddSingleton<LocalProcessRunner>();
builder.Services.AddSingleton<DockerRunner>();
builder.Services.AddSingleton<ExecutionDispatcher>();
builder.Services.AddHostedService<WorkspaceCleanupService>();
builder.Services.AddControllers().AddJsonOptions(json =>
{
    json.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    json.JsonSerializerOptions.PropertyNamingPolicy = null;
    json.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.ConfigureHttpJsonOptions(json =>
{
    json.SerializerOptions.PropertyNamingPolicy = null;
    json.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

app.Use(async (context, next) =>
{
    var supplied = context.Request.Headers["X-Executor-Key"].ToString();
    var expected = options.SharedSecret;
    var suppliedBytes = Encoding.UTF8.GetBytes(supplied);
    var expectedBytes = Encoding.UTF8.GetBytes(expected);
    if (!CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(suppliedBytes),
            SHA256.HashData(expectedBytes)))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(new { error = "Invalid executor key." });
        return;
    }

    await next();
});

app.MapGet("/health", (RuntimeRegistry registry) =>
    Results.Ok(new
    {
        status = "ok",
        mode = options.Mode.ToString(),
        runtimes = registry.GetAll().ToDictionary(
            item => item.Name,
            item => item.Available),
    }));

app.MapGet("/languages", (RuntimeRegistry registry) =>
    Results.Ok(registry.GetAll().Select(item => new LanguageInfo(
        item.Name,
        item.DisplayName,
        item.Available,
        item.UnavailableReason)).ToArray()));

app.MapPost("/execute", async (
    ExecuteRequest request,
    ExecutionDispatcher dispatcher,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Language) || string.IsNullOrWhiteSpace(request.Code))
    {
        return Results.BadRequest(new { error = "Language and code are required." });
    }

    if (request.Language.Length > 40 || request.Code.Length > 200_000 ||
        (request.Stdin?.Length ?? 0) > 16_384 ||
        request.TimeoutMs < 1_000 || request.TimeoutMs > 30_000)
    {
        return Results.BadRequest(new { error = "Execution request exceeds an allowed limit." });
    }

    var result = await dispatcher.ExecuteAsync(request, cancellationToken);
    return Results.Json(result, statusCode: result.Status == ExecutionStatus.InfrastructureError ? 503 : 200);
});

app.MapGet("/", () => Results.Ok(new { service = "TeachMeWrong Code Executor" }));

await app.RunAsync();
