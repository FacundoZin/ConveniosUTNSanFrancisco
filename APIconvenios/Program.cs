using APIconvenios.Infrastructure.Background;
using APIconvenios.Domain.Enums;
using APIconvenios.Infrastructure.Persistence.Data;
using APIconvenios.Presentation.Serialization.JsonConverters;
using APIconvenios.Infrastructure.Logging;
using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Application.Abstractions.Services;
using APIconvenios.Presentation.Middlewares;
using APIconvenios.Domain.Entities;
using APIconvenios.Infrastructure.Persistence.Repositories;
using APIconvenios.Application.Services;
using APIconvenios.Infrastructure.Persistence.UnitOfWork;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

// Carga variables desde el archivo .env si existe (no se commitea al repositorio).
// No pisa variables ya definidas en el entorno real: tienen prioridad las del sistema.
static void CargarDotEnv()
{
    foreach (var inicio in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
    {
        var dir = Path.GetFullPath(inicio);
        for (var i = 0; i < 8 && !string.IsNullOrEmpty(dir); i++)
        {
            var candidato = Path.Combine(dir, ".env");
            if (File.Exists(candidato))
            {
                foreach (var linea in File.ReadAllLines(candidato))
                {
                    var limpia = linea.Trim();
                    if (limpia.Length == 0 || limpia.StartsWith("#")) continue;
                    var separador = limpia.IndexOf('=');
                    if (separador <= 0) continue;
                    var clave = limpia[..separador].Trim();
                    var valor = limpia[(separador + 1)..].Trim().Trim('"');
                    if (Environment.GetEnvironmentVariable(clave) is null)
                        Environment.SetEnvironmentVariable(clave, valor);
                }
                return;
            }
            dir = Path.GetDirectoryName(dir);
        }
    }
}

CargarDotEnv();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWindowsService(Options => Options.ServiceName = "API Convenios UTN");

var port = Environment.GetEnvironmentVariable("PORT");
var runningInContainer = string.Equals(
    Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER"),
    "true",
    StringComparison.OrdinalIgnoreCase);

if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}
else if (!runningInContainer)
{
    builder.WebHost.UseUrls("http://localhost:8888");
}

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//var appDirectory = AppDomain.CurrentDomain.BaseDirectory;
/*var dbPath = Path.Combine(
    appDirectory,
    "SistemaConveniosUTN",
    "SistemaConveniosUTN.db"
);
var LogPath = Path.Combine(
    appDirectory,
    "SistemaConveniosUTN",
    "Logs"
);*/

var configuredDataDir = builder.Configuration["Storage:DataDir"];
var configuredDocumentsPath = builder.Configuration["Storage:DocumentsPath"];
var documentsPath = !string.IsNullOrWhiteSpace(configuredDocumentsPath)
    ? configuredDocumentsPath
    : !string.IsNullOrWhiteSpace(configuredDataDir)
        ? Path.Combine(configuredDataDir, "documents")
        : @"C:\conveniosdocuments\";

string baseDataDir;
string LogPath;
if (!string.IsNullOrWhiteSpace(configuredDataDir))
{
    baseDataDir = configuredDataDir;
    LogPath = Path.Combine(baseDataDir, "logs", "api.log");
}
else
{
    baseDataDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SistemaConveniosUTNv3"
    );
    LogPath = Path.Combine(baseDataDir, "Logs");
}

var dbPath = Path.Combine(baseDataDir, "SistemaConveniosUTN.db");

Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);

builder.Services.AddDbContextFactory<ApplicationDbContext>(opt =>
    opt.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddScoped<IConveniosStateService, ConveniosStateService>();
builder.Services.AddScoped<IConvenioMarcoService, ConveniosMarcosServices>();
builder.Services.AddScoped<IConvenioEspecifcoService, ConvenioEspecificoService>();
builder.Services.AddScoped<IConvenioFilterService, ConveniosFilterService>();
builder.Services.AddScoped<IConvenioGetterService, ConveniosGetterService>();
builder.Services.AddScoped<IConveniosDocumentManager, ConveniosDocumentsManager>();
builder.Services.AddScoped<IValidateConveniosService, ValidateConveniosService>();
builder.Services.AddScoped<IEmpresaService, EmpresaService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IInvolucradosService, InvolucradosService>();


builder.Services.AddScoped<_UnitOfWork>();
builder.Services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<_UnitOfWork>());

builder.Services.AddScoped<IConvenioEspecificoRepository, ConvenioEspecificoRepository>();
builder.Services.AddScoped<IConvenioEspecificoReadRepository, ConvenioEspecificoReadRepository>();
builder.Services.AddScoped<IConvenioMarcoRepository, ConveniosMarcoRepository>();
builder.Services.AddScoped<IConvenioMarcoReadRepository, ConvenioMarcoReadRepository>();
builder.Services.AddScoped<ICarreraRepository, CarrerasRepository>();
builder.Services.AddScoped<IEmpresaRepository, EmpresaRepository>();
builder.Services.AddScoped<IInvolucradosRepository, InvolucradosRepository>();
builder.Services.AddScoped<IArchivosRepository, ArchivosRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddSingleton<ILogger>(new FileLogger(LogPath));

// Registro del hosted service
builder.Services.AddHostedService<BackgroundSetConvStateService>();


static bool IsOriginAllowed(string? origin, string[] configuredOrigins, bool allowLocalOrigins)
{
    if (string.IsNullOrWhiteSpace(origin))
        return false;

    if (allowLocalOrigins &&
        (origin == "http://localhost:5173" ||
         origin == "http://127.0.0.1:5173" ||
         origin == "null" ||
         origin.StartsWith("file://", StringComparison.OrdinalIgnoreCase)))
    {
        return true;
    }

    if (!Uri.TryCreate(origin, UriKind.Absolute, out var originUri))
        return false;

    foreach (var pattern in configuredOrigins)
    {
        var trimmed = pattern.Trim().TrimEnd('/');
        if (string.IsNullOrEmpty(trimmed))
            continue;

        if (string.Equals(origin.TrimEnd('/'), trimmed, StringComparison.OrdinalIgnoreCase))
            return true;

        // Supports wildcard subdomains such as https://*.vercel.app (never matches bare apex domain)
        const string wildcardMarker = "://*.";
        var wildcardIdx = trimmed.IndexOf(wildcardMarker, StringComparison.OrdinalIgnoreCase);
        if (wildcardIdx > 0)
        {
            var expectedScheme = trimmed[..wildcardIdx];
            var baseDomain = trimmed[(wildcardIdx + wildcardMarker.Length)..];
            if (string.Equals(originUri.Scheme, expectedScheme, StringComparison.OrdinalIgnoreCase) &&
                originUri.IsDefaultPort &&
                originUri.Host.EndsWith("." + baseDomain, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
    }

    return false;
}

var configuredOrigins = (builder.Configuration["Cors:AllowedOrigins"] ?? string.Empty)
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
var crossSiteCookie = builder.Configuration.GetValue<bool>("AuthCookie:CrossSite");
var allowLocalOrigins = builder.Environment.IsDevelopment() || !crossSiteCookie;

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("MiPolicyElectron", policy =>
    {
        // Orígenes explícitos: Vite/Electron solo cuando no hay cookie cross-site de producción,
        // más los orígenes configurados en Cors:AllowedOrigins.
        policy.SetIsOriginAllowed(origin => IsOriginAllowed(origin, configuredOrigins, allowLocalOrigins))
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter());
    });

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "convenios_auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = crossSiteCookie ? SameSiteMode.None : SameSiteMode.Lax;
        options.Cookie.SecurePolicy = crossSiteCookie
            ? CookieSecurePolicy.Always
            : CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
        options.SlidingExpiration = true;

        // Para una API no tiene sentido redirigir: respondemos con 401/403.
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

// database migration
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();

    // 👉 Seed del usuario admin (siempre, independiente de --seed)
    // Las credenciales SOLO se leen de variables de entorno; nunca hardcodeadas.
    var adminUsername = Environment.GetEnvironmentVariable("ADMIN_USER__NAME");
    var adminPassword = Environment.GetEnvironmentVariable("ADMIN_USER__PASSWORD");
    var adminDisplayName = Environment.GetEnvironmentVariable("ADMIN_USER__DISPLAY_NAME");

    if (string.IsNullOrWhiteSpace(adminUsername) ||
        string.IsNullOrWhiteSpace(adminPassword) ||
        string.IsNullOrWhiteSpace(adminDisplayName))
    {
        Console.WriteLine(
            "ERROR: no se pudo crear el usuario admin. " +
            "Defina las variables de entorno ADMIN_USER__NAME, ADMIN_USER__PASSWORD y ADMIN_USER__DISPLAY_NAME.");
    }
    else if (!dbContext.Usuarios.Any(u => u.Username == adminUsername))
    {
        dbContext.Usuarios.Add(new Usuario
        {
            Username = adminUsername,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword),
            Nombre = adminDisplayName,
            Rol = RolUsuario.Administrador,
            FechaCreacion = DateTime.UtcNow
        });
        dbContext.SaveChanges();
        Console.WriteLine($"Usuario admin '{adminUsername}' creado.");
    }

    // 👉 Lógica de Seeding por consola o al iniciar en entornos de prueba
    if (args.Contains("--seed"))
    {
        DbSeeder.Seed(dbContext, documentsPath);
        Console.WriteLine("Seeding finalizado. Saliendo...");
        return;
    }

    if (string.Equals(Environment.GetEnvironmentVariable("SEED_ON_STARTUP"), "true", StringComparison.OrdinalIgnoreCase) &&
        !dbContext.Empresas.Any())
    {
        DbSeeder.Seed(dbContext, documentsPath);
    }
}

// Configure the HTTP request pipeline.
app.UseMiddleware<GlobalExceptionHandler>();
app.UseForwardedHeaders();

var enableSwagger = app.Environment.IsDevelopment() ||
    string.Equals(Environment.GetEnvironmentVariable("ENABLE_SWAGGER"), "true", StringComparison.OrdinalIgnoreCase);

if (enableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("MiPolicyElectron");
//app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous();
app.MapControllers();

app.Run();
