namespace Infrastructure.Persistence;

public sealed class SqliteOptions
{
    public string ConnectionString { get; set; } = "Data Source=cityplaces.db";
}