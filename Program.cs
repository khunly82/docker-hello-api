var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Bonjour depuis un conteneur !");

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/info", () => new
{
    hostname = Environment.MachineName,
    os = System.Runtime.InteropServices.RuntimeInformation.OSDescription,
    runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
    environment = app.Environment.EnvironmentName,
});

app.Run();
