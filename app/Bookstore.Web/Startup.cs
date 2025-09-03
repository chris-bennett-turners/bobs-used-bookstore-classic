using Microsoft.Owin;
using Owin;
using System;
using NLog;


[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }

    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                var config = new NLog.Config.LoggingConfiguration();

                // Configure targets and rules
                var consoleTarget = new NLog.Targets.ConsoleTarget("console");
                config.AddRule(LogLevel.Info, LogLevel.Fatal, consoleTarget);

                // Apply configuration
                LogManager.Configuration = config;

                LogManager.GetCurrentClassLogger().Info("Logging initialized");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to configure logging: {ex.Message}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            // Initialize configuration settings
            Console.WriteLine("Configuration initialized");
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            // Configure dependency injection
            Console.WriteLine("Dependency injection configured");
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            // Configure authentication
            Console.WriteLine("Authentication configured");
        }
    }
}