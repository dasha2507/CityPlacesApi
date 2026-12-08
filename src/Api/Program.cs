using Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

string dbFilePath = Path.Combine(AppContext.BaseDirectory, "cityplaces.db");
string connectionString = $"Data Source={dbFilePath}";

builder.Services.AddInfrastructure(connectionString);

var app = builder.Build();

app.Lifetime.ApplicationStarted.Register(() =>
{
    app.Logger.LogInformation("SQLite database path for DBeaver: {DbPath}", dbFilePath);
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }