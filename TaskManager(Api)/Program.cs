
using Azure.Identity;
using Microsoft.ApplicationInsights.Extensibility;
using Serilog;
using TaskManager_Api_.Infrastructure;

namespace TaskManager_Api_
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
            builder.Services.AddSwaggerGen();

            //Key Vault
            builder.Configuration.AddAzureKeyVault(new Uri(builder.Configuration["KeyVault:VaultUri"]), new DefaultAzureCredential());
            
            //My Config
            ConfigurationService.ConfigureServices(builder.Services, builder.Configuration);

            //Logger
            builder.Services.AddApplicationInsightsTelemetry(builder.Configuration["ApplicationInsightsInstrumentationKey"]);

            var applicationInsightConnectionStrings = builder.Configuration["ApplicationInsightsConnectionString"];

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.ApplicationInsights(
                new TelemetryConfiguration { ConnectionString = applicationInsightConnectionStrings },
                TelemetryConverter.Traces)
                .CreateLogger();

            builder.Host.UseSerilog(Log.Logger);
            builder.Services.AddLogging(x => x.AddSerilog());

            var app = builder.Build();
            
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                
            }

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
