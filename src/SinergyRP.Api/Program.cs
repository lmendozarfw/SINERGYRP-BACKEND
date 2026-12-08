using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using SinergyRP.Api.Middlewares;
using SinergyRP.Application;
using SinergyRP.Application.Seguridad;
using SinergyRP.Infrastructure;
using SinergyRP.Infrastructure.Persistencia.Semillas;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(opciones =>
    {
        opciones.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddOpenApi(opciones =>
{
    opciones.AddDocumentTransformer((documento, _, _) =>
    {
        documento.Info.Title = "SinergyRP";
        documento.Info.Version = "v1";
        documento.Info.Description =
            """
            API del ERP. La organización sale del JWT (claim organizacionId).
            CXP: proveedor, orden, recepción parcial, factura con validación 3-tripartita, programación y pago.
            CXC: cliente, documentos de cobro, proyección y cobro con complemento de pago.
            Rol TESORERIA prepara y ejecuta. Rol DIRECCION autoriza o rechaza.
            """;
        return Task.CompletedTask;
    });
});
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var jwt = builder.Configuration.GetSection(OpcionesJWT.CON_NOMBRE_SECCION).Get<OpcionesJWT>() ?? throw new InvalidOperationException("Falta la sección JWT.");
builder.Services.Configure<OpcionesJWT>(builder.Configuration.GetSection(OpcionesJWT.CON_NOMBRE_SECCION));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            NameClaimType = JwtRegisteredClaimNames.UniqueName,
            RoleClaimType = "role",
            ValidateIssuer = true,
            ValidIssuer = jwt.Emisor,
            ValidateAudience = true,
            ValidAudience = jwt.Audiencia,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.ClaveSecreta)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();


// Configuración de Sentry
builder.WebHost.UseSentry(o =>
{
    o.Dsn = builder.Configuration["Sentry:Dsn"];

    o.Debug = builder.Environment.IsDevelopment();

    // Sin monitoreo de rendimiento por ahora
    o.TracesSampleRate = 0.0;

    o.EnableLogs = true;
});
// Configuración de Sentry

// Configuración de OCRS
builder.Services.AddCors(options =>
{
    options.AddPolicy("all", policy =>
    {
        policy.AllowAnyHeader();
        policy.AllowAnyMethod();
        policy.AllowCredentials();
        policy.WithOrigins("http://localhost:4200");
    });
});
// Configuración de OCRS

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<SemillaBase>().SembrarAsync();
}

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseCors("all");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(opciones => opciones.WithTitle("SinergyRP"));
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


app.Run();