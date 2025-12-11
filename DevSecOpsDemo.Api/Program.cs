using DevSecOpsDemo.Api.Models;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Configurar Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "DevSecOpsDemo API",
        Version = "v1",
        Description = "API Minimal de demostración con endpoints de salud y operaciones matemáticas",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "DevSecOps Team",
            Email = "team@devsecops.demo"
        }
    });
});

var app = builder.Build();

// Habilitar Swagger UI
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "DevSecOpsDemo API v1");
    options.RoutePrefix = "swagger"; // Swagger estará en /swagger
    options.DocumentTitle = "DevSecOpsDemo API - Documentación Interactiva";
});

// Página de documentación (Swagger-like)
app.MapGet("/", () => Results.Content(@"
<!DOCTYPE html>
<html lang='es'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>DevSecOpsDemo API - Documentación</title>
    <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background: #f5f5f5; padding: 20px; }
        .container { max-width: 1200px; margin: 0 auto; background: white; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }
        .header { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 30px; border-radius: 8px 8px 0 0; }
        .header h1 { font-size: 2.5em; margin-bottom: 10px; }
        .header p { font-size: 1.1em; opacity: 0.9; }
        .content { padding: 30px; }
        .endpoint { background: #f9f9f9; border-left: 4px solid #667eea; padding: 20px; margin: 20px 0; border-radius: 4px; }
        .endpoint h2 { color: #333; margin-bottom: 10px; }
        .method { display: inline-block; padding: 5px 15px; border-radius: 4px; font-weight: bold; margin-right: 10px; }
        .get { background: #61affe; color: white; }
        .post { background: #49cc90; color: white; }
        .route { font-family: 'Courier New', monospace; font-size: 1.1em; color: #333; }
        .description { margin: 15px 0; color: #666; line-height: 1.6; }
        .code-block { background: #2d2d2d; color: #f8f8f2; padding: 15px; border-radius: 4px; overflow-x: auto; margin: 10px 0; }
        .code-block code { font-family: 'Courier New', monospace; font-size: 0.9em; }
        .response { margin-top: 10px; }
        .response-title { font-weight: bold; margin: 10px 0 5px 0; color: #555; }
        .status-code { display: inline-block; padding: 3px 8px; border-radius: 3px; font-size: 0.9em; margin-right: 5px; }
        .status-200 { background: #49cc90; color: white; }
        .status-400 { background: #f93e3e; color: white; }
        .footer { text-align: center; padding: 20px; color: #999; border-top: 1px solid #eee; }
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🚀 DevSecOpsDemo API</h1>
            <p>API Minimal de demostración con endpoints de salud y operaciones matemáticas</p>
        </div>
        <div class='content'>
            <div class='endpoint'>
                <h2>
                    <span class='method get'>GET</span>
                    <span class='route'>/api/health</span>
                </h2>
                <div class='description'>
                    <p><strong>Descripción:</strong> Verifica el estado de salud del servicio.</p>
                    <p><strong>Autenticación:</strong> No requerida</p>
                </div>
                <div class='response'>
                    <p class='response-title'>Respuestas:</p>
                    <p><span class='status-code status-200'>200 OK</span> Servicio funcionando correctamente</p>
                    <div class='code-block'>
                        <code>{
  ""Status"": ""ok""
}</code>
                    </div>
                </div>
            </div>

            <div class='endpoint'>
                <h2>
                    <span class='method post'>POST</span>
                    <span class='route'>/api/suma</span>
                </h2>
                <div class='description'>
                    <p><strong>Descripción:</strong> Realiza la suma de dos números enteros.</p>
                    <p><strong>Autenticación:</strong> No requerida</p>
                    <p><strong>Content-Type:</strong> application/json</p>
                </div>
                <div class='response'>
                    <p class='response-title'>Body de la solicitud:</p>
                    <div class='code-block'>
                        <code>{
  ""A"": 5,
  ""B"": 3
}</code>
                    </div>
                    <p class='response-title'>Respuestas:</p>
                    <p><span class='status-code status-200'>200 OK</span> Suma calculada exitosamente</p>
                    <div class='code-block'>
                        <code>{
  ""Resultado"": 8
}</code>
                    </div>
                    <p><span class='status-code status-400'>400 Bad Request</span> Body inválido o nulo</p>
                    <div class='code-block'>
                        <code>{
  ""Mensaje"": ""El body de la solicitud no puede ser nulo.""
}</code>
                    </div>
                </div>
            </div>
        </div>
        <div class='footer'>
            <p>DevSecOpsDemo API v1.0 | .NET 10 Minimal API | © 2025</p>
        </div>
    </div>
</body>
</html>
", "text/html"))
.WithName("GetDocumentation")
.ExcludeFromDescription();

// Endpoint de salud
app.MapGet("/api/health", () =>
{
    return Results.Ok(new HealthResponse("ok"));
})
.WithName("GetHealth")
.WithDescription("Verifica el estado de salud del servicio")
.WithSummary("Health Check")
.WithTags("Health")
.Produces<HealthResponse>(StatusCodes.Status200OK);

// Endpoint de suma
app.MapPost("/api/suma", (SumaRequest? request) =>
{
    if (request is null)
    {
        return Results.BadRequest(new ErrorResponse("El body de la solicitud no puede ser nulo."));
    }

    var resultado = request.A + request.B;
    return Results.Ok(new SumaResponse(resultado));
})
.WithName("PostSuma")
.WithDescription("Realiza la suma de dos números enteros y retorna el resultado")
.WithSummary("Sumar dos números")
.WithTags("Operaciones Matemáticas")
.Produces<SumaResponse>(StatusCodes.Status200OK)
.Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

app.Run();

// Hacer el Program accesible para pruebas de integración
public partial class Program { }
