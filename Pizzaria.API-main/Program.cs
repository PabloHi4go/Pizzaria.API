using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MySqlConnector;
using Pizzaria.API.Auth;
using Pizzaria.API.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------
builder.Services.AddControllers();

// Repositories
builder.Services.AddScoped<PizzaRepository>();
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<VendaRepository>();
builder.Services.AddScoped<AdminRepository>();
builder.Services.AddScoped<AcompanhamentoRepository>();
builder.Services.AddScoped<BordaPizzaRepository>();
builder.Services.AddScoped<TipoPizzaRepository>();
builder.Services.AddScoped<StatusRepository>();
builder.Services.AddScoped<DashboardRepository>();

// Auth
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<TokenService>();

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()
          ?? throw new InvalidOperationException("Seção 'Jwt' ausente em appsettings.json.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ClockSkew = TimeSpan.FromMinutes(2)
        };
    });

builder.Services.AddAuthorization();

// Swagger com botão de Authorization
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Pizzaria.API", Version = "v1" });

    var scheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cole o token JWT gerado por /api/auth/admin/login.",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    c.AddSecurityDefinition("Bearer", scheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement { { scheme, new List<string>() } });
});

builder.Services.AddCors(o => o.AddPolicy("LiberadoGeral", p =>
    p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

// ---------- Inicialização do banco ----------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
await InicializarBancoAsync(connectionString);

var app = builder.Build();

// ---------- Pipeline ----------
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("LiberadoGeral");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

static async Task InicializarBancoAsync(string connectionString)
{
    var scriptPath = new[]
    {
        Path.Combine(AppContext.BaseDirectory, "init.sql"),
        Path.Combine(AppContext.BaseDirectory, "Scripts", "CriarBanco.sql")
    }.FirstOrDefault(File.Exists)
        ?? throw new FileNotFoundException("Script de criação do banco não encontrado.");

    var script = await File.ReadAllTextAsync(scriptPath);
    const int max = 15;
    for (var i = 1; ; i++)
    {
        try
        {
            await using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = script;
            await cmd.ExecuteNonQueryAsync();
            Console.WriteLine("Banco inicializado com sucesso.");
            return;
        }
        catch (MySqlException ex) when (i < max)
        {
            Console.WriteLine($"MySQL indisponível (tentativa {i}/{max}): {ex.Message}");
            await Task.Delay(TimeSpan.FromSeconds(4));
        }
    }
}