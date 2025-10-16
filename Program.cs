using System;
using Serilog;
using Microsoft.Extensions.Configuration;

internal class Program
{
    private static int Main(string[] args)
    {
        // Load configuration from appsettings.json
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables(prefix: "APP_")
            .Build();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        // Display configured sinks information
        DisplaySinksConfiguration(configuration);

        try
        {
            Log.Information("Application started");
            Log.Debug("This is a debug message (may be filtered by sinks)");
            Log.Warning("This warning should go to both Datadog sinks (subject to per-sink levels)");

            // Simulate some work
            for (int i = 0; i < 3; i++)
            {
                Log.Information("Processing item {Item}", i);
            }

            // Simulate an error
            try
            {
                throw new InvalidOperationException("Test exception to verify Datadog ingestion");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while processing");
            }

            Log.Information("Application finished successfully");
            return 0;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly");
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    private static void DisplaySinksConfiguration(IConfiguration configuration)
    {
        Console.WriteLine("=================================================");
        Console.WriteLine("SERILOG CONFIGURATION LOADED");
        Console.WriteLine("=================================================");
        
        var sinks = configuration.GetSection("Serilog:WriteTo").GetChildren();
        int sinkCount = 0;
        
        foreach (var sink in sinks)
        {
            sinkCount++;
            var sinkName = sink.GetValue<string>("Name");
            Console.WriteLine($"\n✓ Sink #{sinkCount}: {sinkName}");
            
            if (sinkName == "DatadogLogs")
            {
                var url = sink.GetValue<string>("Args:configuration:url");
                var service = sink.GetValue<string>("Args:service");
                var minLevel = sink.GetValue<string>("Args:restrictedToMinimumLevel");
                var tags = sink.GetSection("Args:tags").Get<string[]>();
                
                Console.WriteLine($"  - Service: {service}");
                Console.WriteLine($"  - URL: {url}");
                Console.WriteLine($"  - Min Level: {minLevel}");
                Console.WriteLine($"  - Tags: {string.Join(", ", tags ?? Array.Empty<string>())}");
            }
        }
        
        Console.WriteLine($"\n=================================================");
        Console.WriteLine($"Total sinks loaded: {sinkCount}");
        Console.WriteLine("=================================================\n");
    }
}