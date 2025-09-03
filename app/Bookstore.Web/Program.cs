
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
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity.SqlServer;
using System.Data.Entity;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;

namespace Bookstore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration sources
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Configure Entity Framework 6 database
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            if (connectionString != null)
            {
                // Set the default connection factory for EF6
                Database.SetInitializer(new CreateDatabaseIfNotExists<DbContext>());
                // You can register your DbContext in the services collection if needed
                builder.Services.AddScoped<DbContext>((serviceProvider) => {
                    // Create and configure your DbContext here
                    return new DbContext(connectionString);
                });
            }

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                {
                    // Configure JSON serialization if needed
                });

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options => {
                    // Configure global filters if needed
                })
                .AddNewtonsoftJson();

            // Add client-side validation settings
            builder.Services.Configure<MvcOptions>(options =>
            {
                options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(
                    (x) => $"The value '{x}' is invalid.");
            });

            // Add logging
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Add service configurations based on Web.config appSettings
            ConfigureServices(builder);

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment() ||
                builder.Configuration["Environment"] == "Development")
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

            // Configure bundling and minification
            // In .NET Core, use WebOptimizer or other bundling solutions
            // Or use bundling via npm/webpack

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
            });

            // Configure global exception handling
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature?.Error;

                    logger.LogError(exception, "Unhandled exception");

                    await context.Response.WriteAsync("An unexpected error occurred.");
                });
            });

            app.Run();
        }

        private static void ConfigureServices(WebApplicationBuilder builder)
        {
            // Configure services based on appSettings from Web.config
            var authService = builder.Configuration["Services/Authentication"];
            var dbService = builder.Configuration["Services/Database"];
            var fileService = builder.Configuration["Services/FileService"];
            var imageValidationService = builder.Configuration["Services/ImageValidationService"];
            var loggingService = builder.Configuration["Services/LoggingService"];

            // Configure AWS services when needed
            if (authService == "aws")
            {
                // Configure AWS authentication
                var cognitoClientId = builder.Configuration["Authentication/Cognito/LocalClientId"];
                var cognitoAppRunnerClientId = builder.Configuration["Authentication/Cognito/AppRunnerClientId"];
                var cognitoMetadataAddress = builder.Configuration["Authentication/Cognito/MetadataAddress"];
                var cognitoDomain = builder.Configuration["Authentication/Cognito/CognitoDomain"];

                // Add AWS authentication services
            }

            if (fileService == "aws")
            {
                // Configure AWS file services
                var bucketName = builder.Configuration["Files/BucketName"];
                var cloudFrontDomain = builder.Configuration["Files/CloudFrontDomain"];

                // Add AWS file services
            }
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }
}