using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using PokemonTCGApi.Application.Authentication.Services;
using PokemonTCGApi.Application.Exceptions.Middleware;
using PokemonTCGApi.Application.Helpers;
using PokemonTCGApi.Application.JWT.Services;
using PokemonTCGApi.Application.Models;
using PokemonTCGApi.Application.Services.Cards;
using PokemonTCGApi.Application.Services.Collections;
using PokemonTCGApi.Application.Services.Users;
using PokemonTCGApi.Infrastructure.Data;
using System.Text;




var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In= ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\""
    });
    c.AddSecurityRequirement(document => new()
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

// DbContext
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=cosmetics.db"));

// 👇 AQUI (ANTES DO BUILD)
builder.Services.AddScoped<ICardsService, CardsService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICollectionService, CollectionService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IAuthUserService, AuthUserService>();
builder.Services.AddScoped<IJWTService, JWTService>();
builder.Services.AddScoped<IHelpers, CheckEmailAvailability>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme) //Minha API usa autenticação e O tipo será JWT Bearer.


    //adcionando a configuração do JWT Bearer
    .AddJwtBearer(c =>
    {

        var jwtSection =
                builder.Configuration.GetRequiredSection("Jwt");

        c.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ///////////////////////////////
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSection["Key"]!))
        };
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
