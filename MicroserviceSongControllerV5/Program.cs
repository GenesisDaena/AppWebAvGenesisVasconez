using System.Reflection;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Interfaces;
using MicroserviceSongControllerV5.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Cadena de conexión definida en appsettings.json.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection' en appsettings.json.");

// Registro del DbContext con Entity Framework Core y SQL Server.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(connectionString));

// Inyección de dependencias: el controlador recibe la interfaz ISongService.
builder.Services.AddScoped<ISongService, SongService>();

// Controladores de la Web API (enfoque Controllers).
builder.Services.AddControllers();

// Respuestas de error uniformes con el estándar ProblemDetails (RFC 7807).
builder.Services.AddProblemDetails();

// Documentación interactiva de la API con Swagger / OpenAPI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PoliMusic · Song API",
        Version = "v1",
        Description = "Microservicio REST con ASP.NET Core Controllers y Entity Framework Core para gestionar canciones de la tabla TBL_SONG."
    });

    // Incorpora los comentarios XML de los controladores y modelos en Swagger.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Manejo global de errores: 4xx para solicitudes mal formadas y 500 para errores internos.
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        // BadHttpRequestException corresponde a JSON inválido o tipos de datos incorrectos.
        var statusCode = exception is BadHttpRequestException badRequest
            ? badRequest.StatusCode
            : StatusCodes.Status500InternalServerError;

        var title = statusCode == StatusCodes.Status500InternalServerError
            ? "Error interno del servidor."
            : "Solicitud inválida.";

        var detail = statusCode == StatusCodes.Status500InternalServerError
            ? "Ocurrió un error inesperado al procesar la solicitud."
            : "El cuerpo de la solicitud no tiene un formato válido. Verifica el JSON y los tipos de datos enviados.";

        await Results.Problem(title: title, detail: detail, statusCode: statusCode)
            .ExecuteAsync(context);
    });
});

// Completa con ProblemDetails las respuestas de error sin cuerpo (por ejemplo, rutas inexistentes).
app.UseStatusCodePages();

// Archivos estáticos del tema visual de Swagger (CSS y favicon).
app.UseStaticFiles();

// Swagger UI disponible en /swagger.
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "PoliMusic Song API v1");
    options.DocumentTitle = "PoliMusic · Song API";
    options.HeadContent = """
        <link rel="icon" type="image/svg+xml" href="/favicon.svg" />
        <link rel="stylesheet" href="/swagger-theme.css" />
        """;
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
