using Microsoft.Data.SqlClient;

const string databaseName = "DotNetDbConnectDemo";

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:1000");

var app = builder.Build();

app.MapGet("/", async () =>
{
    var dbHost = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
    var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "YourStrongPassword@123";
    var masterConnectionString = $"Server={dbHost},1433;Database=master;User Id=sa;Password={dbPassword};TrustServerCertificate=true";
    var appConnectionString = $"Server={dbHost},1433;Database={databaseName};User Id=sa;Password={dbPassword};TrustServerCertificate=true";

    await using (var masterConnection = new SqlConnection(masterConnectionString))
    {
        await masterConnection.OpenAsync();

        await using var setupCommand = masterConnection.CreateCommand();
        setupCommand.CommandText = $"""
            IF DB_ID(N'{databaseName}') IS NULL
                CREATE DATABASE [{databaseName}];
            """;
        await setupCommand.ExecuteNonQueryAsync();
    }

    await using var connection = new SqlConnection(appConnectionString);
    await connection.OpenAsync();

    await using var command = connection.CreateCommand();
    command.CommandText = """
        IF OBJECT_ID(N'dbo.ConnectionChecks', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.ConnectionChecks (
                Id int IDENTITY(1,1) PRIMARY KEY,
                CheckedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
            );
        END;

        INSERT INTO dbo.ConnectionChecks DEFAULT VALUES;
        SELECT 1;
        """;
    await command.ExecuteNonQueryAsync();

    return Results.Text("hey i m connected", "text/plain");
});

app.Run();
