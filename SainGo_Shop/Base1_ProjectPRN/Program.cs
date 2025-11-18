using Microsoft.EntityFrameworkCore;
using Infrastructure;
using Application;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Infrastructure.Services.Token;
using Microsoft.Extensions.Options;
using Base1_ProjectPRN.Handlers;
using System.Text.Json;
using Infrastructure.Data;
using CloudinaryDotNet;
namespace Base1_ProjectPRN
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            });

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "SainGoMart API",
                    Version = "v1"
                });

                options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Description = "Nhập token với format: Bearer {your token}"
                });

                options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });


            builder.Services.AddDbContext<SaingomartContext>(options =>
                options.UseMySql(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    new MySqlServerVersion(new Version(8, 0, 36))
                ));
            builder.Services.AddHttpContextAccessor();
            // Đăng ký các service từ tầng Infrastructure
            builder.Services.AddInfrastructureServices(builder.Configuration);
			builder.Services.AddSingleton(provider =>
			{
				var config = builder.Configuration.GetSection("Cloudinary");
				var account = new Account(
					config["CloudName"],
					config["ApiKey"],
					config["ApiSecret"]
				);
				return new Cloudinary(account);
			});

			// Đăng ký các service từ tầng Application
			builder.Services.AddApplicationServices();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:3000") 
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            builder.Services.AddJwtAuthentication(builder.Configuration);
            builder.Services.AddAuthorization();


            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            var app = builder.Build();


            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseExceptionHandler(_ => { });


            app.UseCors("AllowAll");

            app.UseHttpsRedirection();
            app.Use(async (context, next) =>
            {
                var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
                if (!string.IsNullOrEmpty(authHeader))
                {
                    Console.WriteLine($"[🔐 Token Middleware] Received Authorization: {authHeader}");
                }
                else
                {
                    Console.WriteLine("[🔐 Token Middleware] No Authorization header found");
                }

                await next();
            });
            app.UseAuthentication(); 
            app.UseMiddleware<CustomUnauthorizedMiddleware>(); 
            app.UseAuthorization(); 



            app.MapControllers();

            app.Run();
        }
    }
}
