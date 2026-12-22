using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyAsbo.Api.Middlewares;
using MyAsbo.Data.DbContexts;
using MyAsbo.Data.IRepositories;
using MyAsbo.Data.Repositories;
using MyAsbo.Service.Interfaces;
using MyAsbo.Service.Options;
using MyAsbo.Service.Services;
using System.Text;
using Microsoft.OpenApi.Models;
using MyAsbo.Domain.Entities;
using System.Security.Claims;
using MyAsbo.Service.Constants;

namespace MyAsbo.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();


            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            builder.Services.Configure<JwtOptions>(
                builder.Configuration.GetSection(JwtOptions.SectionName));

            builder.Services.AddScoped<ITokenService, TokenService>();

            builder.Services.AddScoped<IAuthService, AuthService>();

            builder.Services.AddScoped<IUserService, UserService>();

            var jwtOptions = builder.Configuration
                .GetSection(JwtOptions.SectionName)
                .Get<JwtOptions>()!;

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options => {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),

                        ValidateIssuer = true,
                        ValidIssuer = jwtOptions.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwtOptions.Audience,

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = async context =>
                        {
                            context.HandleResponse();

                            var message = context.AuthenticateFailure is SecurityTokenExpiredException
                            ? "Token muddati tugagan qaytadan login qiling"
                            : "Avtorizatsiyadan o'tmagan";
                            
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            await context.Response.WriteAsJsonAsync(new { message });
                        },

                        OnForbidden = async context =>
                        {
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                            await context.Response.WriteAsJsonAsync(new
                            {
                                message = "Bu amalni bajarishga ruxsatingiz yo'q"
                            });
                        },

                        OnTokenValidated = async context =>
                        {
                            var userIdClaim = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                            if(!long.TryParse(userIdClaim, out var userId))
                            {
                                context.Fail("Tokenda foydalanuvchi Id si yo'q");
                                return;
                            }

                            var userRepository = context.HttpContext.RequestServices
                            .GetRequiredService<IRepository<User>>();

                            var user = await userRepository.SelectAsync(u => u.Id == userId);

                            if(user is null || !user.IsActive)
                            {
                                context.Fail("Foydalanuvchi topilmadi yoki faolsizlantirilgan");
                                return;
                            }

                            var tokenRole = context.Principal!.FindFirstValue(ClaimTypes.Role);
                            if(tokenRole != user.Role.ToString())
                            {
                                context.Fail("Foydalanuvchi roli o'zgargan");
                                return;
                            }

                            var tokenStamp = context.Principal.FindFirstValue(CustomClaimTypes.SecurityStamp);
                            if(tokenStamp != user.SecurityStamp)
                            {
                                context.Fail("Parol o'zgargan, qaytadan login qiling");
                            }
                        }
                    };
                
                });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Login'dan olingan tokenni kiriting (\"Bearer\" so'zisiz)"
                });

                var securityScheme = new OpenApiSecurityScheme
                {

                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                };

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {  securityScheme, Array.Empty<string>()}
                });
            });

            var app = builder.Build();

            app.UseMiddleware<ExceptionHandlerMiddleware>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
