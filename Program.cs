using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using TelemetryApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TelemetryStore>();

var app = builder.Build();

app.MapPost("/telemetry", (TelemetryRecord record, TelemetryStore store) =>
{
    if (!record.IsValid())
        return Results.BadRequest("Invalid telemetry data");

    store.AddRecord(record);
    return Results.Ok();
});

app.MapGet("/diagnostics/{clientId}", (string clientId, TelemetryStore store) =>
{
    var record = store.GetLatest(clientId);
    if (record == null)
        return Results.NotFound("Client not found");

    var status = DiagnosticEngine.Evaluate(record);

    return Results.Ok(new
    {
        ClientId = clientId,
        Telemetry = record,
        Status = status
    });
});

app.Run();
