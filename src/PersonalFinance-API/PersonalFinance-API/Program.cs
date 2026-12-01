
using Infra;
using Infra.Interfaces;
using Infra.Interfaces.Repositorios;
using Infra.Repositorios;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PersonalFinance_API.InjecaoDependencia;
using System.Security.Claims;

namespace PersonalFinance_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<IUsuarioAtual, UsuarioAtual>();
            builder.Services.ConfigurarRepositorios();
            builder.Services.ConfigurarServicos();
            builder.Services.ConfigurarSwagger();

            builder.Services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "MeuSaldo.Auth";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
                        ? CookieSecurePolicy.None
                        : CookieSecurePolicy.Always;
                    options.ExpireTimeSpan = TimeSpan.FromDays(7);
                    options.SlidingExpiration = false;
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
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                // Swagger
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.Migrate();
            }

            if (app.Environment.IsDevelopment())
                app.UseHttpsRedirection();

            var spaIndexPath = Path.Combine(app.Environment.WebRootPath ?? "wwwroot", "index.html");
            var spaAvailable = File.Exists(spaIndexPath);
            if (spaAvailable)
            {
                app.UseDefaultFiles();
                app.UseStaticFiles();
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            if (spaAvailable)
                app.MapFallbackToFile("index.html").AllowAnonymous();

            app.Run();
        }
    }

    public class UsuarioAtual(IHttpContextAccessor httpContextAccessor) : IUsuarioAtual
    {
        public int? Id
        {
            get
            {
                var claim = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
                return int.TryParse(claim, out var usuarioId) ? usuarioId : null;
            }
        }
    }
}
