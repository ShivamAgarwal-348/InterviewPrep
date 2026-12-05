var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<RequestAuditLog>();
builder.Services.AddSingleton<ReportCache>();   // captive dependency: a singleton that needs a scoped service

var app = builder.Build();   // in Development, this line throws

app.Use(async (context, next) =>
{
    Console.WriteLine("A: before");
    await next(context);
    Console.WriteLine("A: after");
});

app.Use(async (context, next) =>
{
    if (context.Request.Query.ContainsKey("block"))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        await context.Response.WriteAsync("Blocked by middleware B");   // short-circuit: next is never called
        return;
    }

    Console.WriteLine("B: before");
    await next(context);
    Console.WriteLine("B: after");
});

app.MapGet("/", (RequestAuditLog auditLog) =>
{
    Console.WriteLine("Endpoint runs");
    return Results.Ok(auditLog.RequestId);
});

app.MapGet("/report", (ReportCache reportCache) => Results.Ok(reportCache.CapturedRequestId));

app.Run();

public sealed class RequestAuditLog
{
    public Guid RequestId { get; } = Guid.NewGuid();
}

public sealed class ReportCache
{
    private readonly RequestAuditLog auditLog;

    public ReportCache(RequestAuditLog auditLog)
    {
        this.auditLog = auditLog;
    }

    public Guid CapturedRequestId => auditLog.RequestId;
}