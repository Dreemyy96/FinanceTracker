using System.Collections.Generic;
using System.Text;
using FinanceTracker.Application.HostedServices;
using FinanceTracker.Application.Services.CategoryService;
using FinanceTracker.Application.Services.IdentityService;
using FinanceTracker.Application.Services.TransactionService;
using FinanceTracker.Core.ConfigModels;
using FinanceTracker.Core.Entities;
using FinanceTracker.Core.Interfaces.Repositories;
using FinanceTracker.Infrastructure.Data;
using FinanceTracker.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Telegram.Bot;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                },
            },
            new List<string>()
        }
    });
});


RegisterAuthentication(builder.Services);
RegisterRepositories(builder.Services);
RegisterBackgroundServices(builder.Services);
RegisterServices(builder.Services);
ModelsConfigurations(builder.Services);

var app = builder.Build();

app.UseSwagger().UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "FinanceTracker"));
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


app.Run();


void RegisterBackgroundServices(IServiceCollection services)
{
    services.AddHostedService<TelegramWebhookService>();
}

void RegisterServices(IServiceCollection services)
{
    services.AddTransient<ICategoryService, CategoryService>();
    services.AddTransient<ITransactionService, TransactionService>();
    services.AddTransient<IIdentityService, IdentityService>();
    services.AddTransient<IPasswordHasher<ApplicationUser>, PasswordHasher<ApplicationUser>>();
    services.AddSingleton<ITelegramBotClient>(sp =>
    {
        var config = sp.GetRequiredService<IOptions<TelegramConfigModel>>().Value;
        return new TelegramBotClient(config.AccessToken);
    });
}

void RegisterAuthentication(IServiceCollection services)
{
    services.AddAuthentication(options =>
        {
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(o =>
        {
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = builder.Configuration["Jwt:Audience"],
                ValidateLifetime = true,
                IssuerSigningKey =
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"])),
                ValidateIssuerSigningKey = true
            };
        })
        .AddCookie("TempCookie")
        .AddGoogle(options =>
        {
            options.ClientId = builder.Configuration["Authentication:GoogleSecrets:ClientID"];
            options.ClientSecret = builder.Configuration["Authentication:GoogleSecrets:ClientSecret"];
            options.CallbackPath = "/api/auth/google-callback";
            options.SignInScheme = "TempCookie";
        })
        .AddYandex(options =>
        {
            options.ClientId = builder.Configuration["Authentication:YandexSecrets:ClientID"];
            options.ClientSecret = builder.Configuration["Authentication:YandexSecrets:ClientSecret"];
            options.CallbackPath = "/api/auth/yandex-callback";
            options.SignInScheme = "TempCookie";
        });
}

void RegisterRepositories(IServiceCollection services)
{
    services.AddScoped<DbContext, DbContext>();
    services.AddScoped<ICategoryRepository, CategoryRepository>();
    services.AddScoped<ITransactionRepository, TransactionRepository>();
    services.AddScoped<IUserRepository, UserRepository>();
    services.AddScoped<IPersonalAccountRepository, PersonalAccountRepository>();
}

void ModelsConfigurations(IServiceCollection services)
{
    services.Configure<NpgsqlConfigModel>(builder.Configuration.GetSection("NpgsqlConfig"));
    services.Configure<JwtConfigModel>(builder.Configuration.GetSection("Jwt"));
    services.Configure<TelegramConfigModel>(builder.Configuration.GetSection("Telegram"));
}