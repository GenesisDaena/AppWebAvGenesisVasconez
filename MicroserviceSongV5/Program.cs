using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;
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

// Respuestas de error uniformes con el estándar ProblemDetails (RFC 7807).
builder.Services.AddProblemDetails();

// Documentación interactiva de la API con Swagger / OpenAPI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PoliMusic · Song Microservice",
        Version = "v1",
        Description = "Microservicio REST para gestionar canciones de la tabla TBL_SONG con ASP.NET Core Minimal APIs y Entity Framework Core."
    });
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

// Completa con ProblemDetails las respuestas de error que no tienen cuerpo (por ejemplo, rutas inexistentes).
app.UseStatusCodePages();

// Sirve la página de presentación (wwwroot/index.html) y los archivos estáticos.
app.UseDefaultFiles();
app.UseStaticFiles();

// Swagger UI disponible en /swagger.
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "PoliMusic Song API v1");
    options.DocumentTitle = "PoliMusic · Song Microservice";
    options.HeadContent = """
        <link rel="icon" type="image/svg+xml" href="/favicon.svg" />
        <link rel="stylesheet" href="/swagger-theme.css" />
        """;
});

app.UseHttpsRedirection();

// Endpoints CRUD de canciones.
app.MapSongEndpoints();

app.Run();
