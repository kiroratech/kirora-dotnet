using Kirora;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddKirora(options =>
{
    // Without Kirora:ApiKey, the SDK reads the KIRORA_API_KEY environment variable.
    if (builder.Configuration["Kirora:ApiKey"] is { } apiKey) options.ApiKey = apiKey;
});

var app = builder.Build();
app.MapGet("/kirora/check", async (KiroraClient kirora, CancellationToken token) =>
{
    var caller = await kirora.GetMeAsync(token);
    return Results.Ok(new { workspace = caller.Workspace.Name });
});
app.Run();
