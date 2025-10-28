using Hangfire;
using Hangfire.SqlServer;
using InternshipMonitoringProject.Controllers;
using Microsoft.Owin;
using Owin;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using InternshipMonitoringProject.Models;
using Microsoft.AspNet.SignalR;


[assembly: OwinStartup(typeof(InternshipMonitoringProject.Startup))]

namespace InternshipMonitoringProject
{
    public class Startup
    {
        [Obsolete]
        public void Configuration(IAppBuilder app)
        {
            // Set up Hangfire
            GlobalConfiguration.Configuration.UseSqlServerStorage("Monitoring_InternshipEntities");

            // Set up dependency injection
            var services = new ServiceCollection();
            services.AddScoped<EmailService>(); // Add other dependencies if needed
            services.AddScoped<HomeController>();
            
            // Create a service provider from the service collection
            var serviceProvider = services.BuildServiceProvider();

            // Use the Hangfire background job server
            app.UseHangfireServer();
            var controller = serviceProvider.GetService<HomeController>();
            RecurringJob.AddOrUpdate(() => controller.CheckAndSendUnresolvedErrorsEmail(), Cron.MinuteInterval(3));
            app.MapSignalR();
        }
    }
}
