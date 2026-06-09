using Application;
using Core.Entities;
using Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using WebAppRazor.Extensions;

namespace WebAppRazor
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services
                   .AddRazorPages();


            builder.Services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Auth/Login";
                    options.AccessDeniedPath = "/Auth/Denied";
                    options.ExpireTimeSpan = TimeSpan.FromDays(7);
                    options.SlidingExpiration = true;
                });

            builder.Services
                .AddAuthorization(options =>
                {
                    options.AddPolicy("CandidateOnly", policy => policy.RequireRole("Candidate"));
                    options.AddPolicy("RecruiterOnly", policy => policy.RequireRole("Recruiter"));
                    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
                });

            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("login", o =>
                {
                    o.PermitLimit = 10;
                    o.Window = TimeSpan.FromMinutes(5);
                    o.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    o.QueueLimit = 0;
                });
                options.AddFixedWindowLimiter("forgotPassword", o =>
                {
                    o.PermitLimit = 3;
                    o.Window = TimeSpan.FromMinutes(15);
                    o.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    o.QueueLimit = 0;
                });
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });

            builder.Services.Configure<RouteOptions>(options
                => { options.LowercaseUrls = true; });

            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(builder.Configuration);

            var app = builder.Build();

            // Trust X-Forwarded-* headers when behind a reverse proxy (nginx, Traefik, etc.)
            // This prevents Host Header Injection in emails built from Request.Host.
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor
                                 | ForwardedHeaders.XForwardedHost
                                 | ForwardedHeaders.XForwardedProto
            });

            var uploadsRoot = Path.Combine(app.Environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsRoot);

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }
            else
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseStatusCodePagesWithReExecute("/Error", "?code={0}");

            app.UseHttpsRedirection();

            app.UseRateLimiter();

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapStaticAssets();

            // Legacy candidate offers listing was consolidated into /Index.
            app.MapGet("/offers", context =>
            {
                context.Response.Redirect("/index", permanent: false);
                return Task.CompletedTask;
            });
            app.MapGet("/offers/index", context =>
            {
                context.Response.Redirect("/index", permanent: false);
                return Task.CompletedTask;
            });

            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
