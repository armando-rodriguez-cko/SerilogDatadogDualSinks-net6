# Serilog Dual Datadog Sinks - .NET 6

A minimal .NET 6 console application demonstrating **dual Datadog log sinks** configuration with Serilog, sending logs simultaneously to two different Datadog regions (US and EU).

## Features

- ✅ Dual Datadog sinks configured at the same level
- ✅ US region sink (`intake.logs.datadoghq.com`)
- ✅ EU region sink (`intake.logs.datadoghq.eu`)
- ✅ Different log levels per sink
- ✅ Custom tags per region
- ✅ Console output for verification
- ✅ Configuration-based setup via `appsettings.json`

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or higher
- Valid Datadog API keys for US and/or EU regions
- Network access to Datadog (port 443 for HTTPS)

## Getting Started

### 1. Clone or Download

```bash
cd SerilogDatadogDualSinks-net6
```

### 2. Configure API Keys

Edit `appsettings.json` and replace the placeholder API keys:

- `REPLACE_WITH_API_KEY_US` → Your Datadog US API key
- `REPLACE_WITH_API_KEY_EU` → Your Datadog EU API key

**Note:** Each Datadog site requires its own API key. Get your keys from:
- US: [Datadog US Dashboard](https://app.datadoghq.com/organization-settings/api-keys)
- EU: [Datadog EU Dashboard](https://app.datadoghq.eu/organization-settings/api-keys)

### 3. Run the Application

```bash
dotnet restore
dotnet run
```

## Configuration Overview

The application uses two separate Datadog sinks:

| Sink | Region | URL | Min Level | Tags |
|------|--------|-----|-----------|------|
| US   | United States | `intake.logs.datadoghq.com` | `Information` | `env:dev`, `region:us` |
| EU   | Europe | `intake.logs.datadoghq.eu` | `Warning` | `env:dev`, `region:eu` |

### Key Differences

- **US Sink**: Captures logs from `Information` level and above
- **EU Sink**: Captures logs from `Warning` level and above (more restrictive)

## Sample Output

```
=================================================
SERILOG CONFIGURATION LOADED
=================================================

✓ Sink #1: Console

✓ Sink #2: DatadogLogs
  - Service: sample-app
  - URL: intake.logs.datadoghq.com
  - Min Level: Information
  - Tags: env:dev, region:us

✓ Sink #3: DatadogLogs
  - Service: sample-app
  - URL: intake.logs.datadoghq.eu
  - Min Level: Warning
  - Tags: env:dev, region:eu

=================================================
Total sinks loaded: 3
=================================================

[16:55:44 INF] Application started
[16:55:44 WRN] This warning should go to both Datadog sinks
[16:55:44 INF] Processing item 0
[16:55:44 INF] Processing item 1
[16:55:44 INF] Processing item 2
[16:55:44 ERR] An error occurred while processing
[16:55:44 INF] Application finished successfully
```

## Project Structure

```
SerilogDatadogDualSinks-net6/
├── Program.cs                              # Main application
├── appsettings.json                        # Serilog & Datadog configuration
├── SerilogDatadogDualSinks-net6.csproj     # Project file
└── README.md                               # This file
```

## Dependencies

- **Serilog** (3.1.1) - Core logging library
- **Serilog.Settings.Configuration** (7.0.1) - Configuration-based setup
- **Serilog.Sinks.Console** (5.0.1) - Console output
- **Serilog.Sinks.Datadog.Logs** (0.5.2) - Datadog integration
- **Serilog.Expressions** (4.0.0) - Advanced filtering
- **Microsoft.Extensions.Configuration.Json** (9.0.0) - JSON configuration
- **Microsoft.Extensions.Configuration.EnvironmentVariables** (9.0.0) - Environment variables

## Advanced Configuration

### Using TCP Instead of HTTPS

To use TCP protocol instead of HTTPS, modify `appsettings.json`:

```json
"configuration": {
  "url": "intake.logs.datadoghq.com",
  "port": 10516,
  "useSSL": true,
  "useTCP": true
}
```

### Customizing Tags and Service Name

Adjust the following fields in `appsettings.json`:

```json
"service": "your-app-name",
"tags": ["env:production", "region:us", "version:1.0.0"]
```

### Adjusting Queue and Batch Settings

Control buffering behavior:

```json
"queueLimit": 100000,
"batchSizeLimit": 1000
```

## Troubleshooting

### Logs Not Appearing in Datadog

1. ✅ Verify API keys are correct
2. ✅ Check network connectivity to Datadog endpoints
3. ✅ Ensure log level meets the sink's `restrictedToMinimumLevel`
4. ✅ Wait a few moments for ingestion (Datadog has slight delays)

### Build Warnings

If you see .NET version compatibility warnings, consider upgrading to .NET 8 or suppress warnings by adding to `.csproj`:

```xml
<SuppressTfmSupportBuildWarnings>true</SuppressTfmSupportBuildWarnings>
```

## License

This is a sample project for demonstration purposes.

## Resources

- [Serilog Documentation](https://serilog.net/)
- [Datadog Logs Documentation](https://docs.datadoghq.com/logs/)
- [Serilog Datadog Sink GitHub](https://github.com/DataDog/serilog-sinks-datadog-logs)