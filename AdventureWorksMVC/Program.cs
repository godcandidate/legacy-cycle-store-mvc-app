
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.HttpsPolicy;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;

    namespace AdventureWorksMVC
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;
                AdventureWorks.Business.ConfigHelper.Configuration = builder.Configuration;

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews();

                // Register Web API controllers
                builder.Services.AddControllers();

                // Configure Cookie Authentication (migrated from Forms Authentication)
                builder.Services.AddAuthentication("ADVENTUREWORKS.AUTH")
                    .AddCookie("ADVENTUREWORKS.AUTH", options =>
                    {
                        options.LoginPath = "/Home/Login";
                        options.Cookie.Name = "ADVENTUREWORKS.AUTH";
                        options.ExpireTimeSpan = TimeSpan.FromMinutes(43200);
                        options.SlidingExpiration = true;
                        options.Cookie.Path = "/";
                        options.Cookie.HttpOnly = true;
                    });

                builder.Services.AddAuthorization();

                //Added Services

                var app = builder.Build();

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                // Configure custom error pages (migrated from customErrors in Web.config)
                app.UseStatusCodePagesWithReExecute("/Error", "?statusCode={0}");

                //Added Middleware

                app.UseRouting();

                app.UseAuthentication();
                app.UseAuthorization();

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Map Web API controllers
                app.MapControllers();

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }
