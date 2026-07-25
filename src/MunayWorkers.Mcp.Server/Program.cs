using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MunayWorkers.Mcp.Server.Common;
using MunayWorkers.Mcp.Server.Infrastructure.Database;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(settings: null);

string appSettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
if (File.Exists(appSettingsPath))
{
    builder.Configuration.AddJsonFile(appSettingsPath, optional: false, reloadOnChange: true);
}

builder.Logging.AddConsole(consoleLogOptions =>
{
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

builder.Services.AddScoped<IDbConnection>(sp =>
{
    string connectionString = builder
        .Configuration
        .GetConnectionString("mw-saxsay-mssql")
        ?? throw new InvalidOperationException("Connection string 'mw-saxsay-mssql' not found.");

    SqlConnection connection = new(connectionString);

    if (connection.State == ConnectionState.Closed)
        connection.Open();

    return connection;
});

builder.Services.AddScoped<IMssqlRepository, MssqlRepository>();

IHost app = builder.Build();

await app.RunAsync();