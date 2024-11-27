using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OrdemProducao.Models;
using OrdemProducao.Services;
using OrdemProducao.Services.Interfaces;
using Serilog;
using System.Text;

namespace OrdemProducao.Common.Extensions;

public static class BuilderExtensions
{
    private static readonly IConfiguration Configuration = new ConfigurationBuilder().Build();
    public static WebApplicationBuilder AddArchitectures(this WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(name: "v1", new OpenApiInfo()
            {
                Version = "v1"
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
            {
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "O token precisara estar no cabecalho das requisicoes para realizar a autenticacao da seguinte maneira: \r\n\r\n Bearer + Token."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
        new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
            }
        },
        Array.Empty<string>()
        }
        });

        });
        builder.Services.AddDbContext<AppDbContext>();

        return builder;
    }

    public static WebApplicationBuilder AddServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IOdinCommunicationService, OdinCommunicationService>();
        builder.Services.AddScoped<IGenerateSerialNumberService, GenerateSerialNumberService>();
        builder.Services.AddScoped<IUtilityService, UtilityService>();
        return builder;
    }

    public static WebApplicationBuilder AddToken(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication(x =>
        {
            x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

        }).AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["TokenJWT:Issuer"],
                ValidAudience = builder.Configuration["TokenJWT:Audience"],
                ClockSkew = TimeSpan.Zero,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["TokenJWT:Secret"]!))
            };
        });
        builder.Services.AddAuthorization();

        return builder;
    }

    public static WebApplicationBuilder UseSerilog(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, services, loggerConfig) =>
        {
            loggerConfig
                .ReadFrom.Configuration(context.Configuration) // Lê configurações do appsettings.json
                .WriteTo.Console() // Registra logs no console
                .WriteTo.File(
                    path: "logs/log-.txt", // Caminho do arquivo de log
                    rollingInterval: RollingInterval.Day, // Criação de um novo arquivo por dia
                    retainedFileCountLimit: 7, // Limita a quantidade de arquivos para 7
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}" // Formato de saída
                );
        });

        return builder;
    }
}
