using System.Globalization;
using System.Text;
using CursosApi.DTOs;
using CursosApi.Models;
using CursosApi.Repository;
using CursosApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CursosContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CursosConnection")));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddKeyedScoped<ICommonService<CategoriaDto, CategoriaInsertDto, CategoriaUpdateDto>, CategoriaService>("categoriaService");
builder.Services.AddKeyedScoped<ICommonService<InstructorDto, InstructorInsertDto, InstructorUpdateDto>, InstructorService>("instructorService");
builder.Services.AddKeyedScoped<ICommonService<CursoDto, CursoInsertDto, CursoUpdateDto>, CursoService>("cursoService");
builder.Services.AddKeyedScoped<ICommonService<AlumnoDto, AlumnoInsertDto, AlumnoUpdateDto>, AlumnoService>("alumnoService");
builder.Services.AddKeyedScoped<ICommonService<InscripcionDto, InscripcionInsertDto, InscripcionUpdateDto>, InscripcionService>("inscripcionService");

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddSingleton<IGeneradorToken, GeneradorToken>();
builder.Services.AddTransient<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

builder.Services.AddHttpClient<ITipoCambioService, TipoCambioService>(client =>
    client.BaseAddress = new Uri(builder.Configuration["ApisExternas:TipoCambioUrl"]!));

ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("es");
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
            ClockSkew = TimeSpan.Zero
        };
    });
builder.Services.AddAuthorization();

const string politicaCors = "PoliticaFrontend";
var origenesPermitidos = builder.Configuration.GetSection("Cors:OrigenesPermitidos").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddPolicy(politicaCors, policy =>
        policy.WithOrigins(origenesPermitidos)
              .AllowAnyHeader()
              .AllowAnyMethod()));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors(politicaCors);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
