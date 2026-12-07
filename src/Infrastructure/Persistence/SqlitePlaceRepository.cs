using System.Globalization;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Data.Sqlite;

namespace Infrastructure.Persistence;

public sealed class SqlitePlaceRepository : IPlaceRepository
{
    private readonly string _connectionString;
    private bool _isInitialized;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    public SqlitePlaceRepository(SqliteOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.ConnectionString))
            throw new ArgumentException("Рядок підключення до бази даних не може бути порожнім.", nameof(options));

        _connectionString = options.ConnectionString;
    }

    private async Task EnsureDatabaseInitializedAsync(CancellationToken cancellationToken)
    {
        if (_isInitialized)
            return;

        await _initLock.WaitAsync(cancellationToken);
        try
        {
            if (_isInitialized)
                return;

            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Places (
                    Id TEXT PRIMARY KEY,
                    Name TEXT NOT NULL,
                    Description TEXT NOT NULL,
                    Address TEXT NOT NULL,
                    Category INTEGER NOT NULL,
                    Latitude REAL NOT NULL,
                    Longitude REAL NOT NULL,
                    CreatedAtUtc TEXT NOT NULL
                );
                """;

            await command.ExecuteNonQueryAsync(cancellationToken);
            _isInitialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    public async Task<IReadOnlyList<Place>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseInitializedAsync(cancellationToken);

        var places = new List<Place>();

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Name, Description, Address, Category, Latitude, Longitude, CreatedAtUtc
            FROM Places
            ORDER BY CreatedAtUtc DESC;
            """;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            places.Add(MapRowToPlace(reader));
        }

        return places.AsReadOnly();
    }

    public async Task<IReadOnlyList<Place>> GetByCategoryAsync(
        PlaceCategory category,
        CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseInitializedAsync(cancellationToken);

        var places = new List<Place>();

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Name, Description, Address, Category, Latitude, Longitude, CreatedAtUtc
            FROM Places
            WHERE Category = $category
            ORDER BY CreatedAtUtc DESC;
            """;
        command.Parameters.AddWithValue("$category", (int)category);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            places.Add(MapRowToPlace(reader));
        }

        return places.AsReadOnly();
    }

    public async Task<Place?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseInitializedAsync(cancellationToken);

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Name, Description, Address, Category, Latitude, Longitude, CreatedAtUtc
            FROM Places
            WHERE Id = $id;
            """;
        command.Parameters.AddWithValue("$id", id.ToString());

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapRowToPlace(reader);
        }

        return null;
    }

    public async Task AddAsync(Place place, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(place);
        await EnsureDatabaseInitializedAsync(cancellationToken);

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Places (Id, Name, Description, Address, Category, Latitude, Longitude, CreatedAtUtc)
            VALUES ($id, $name, $description, $address, $category, $latitude, $longitude, $createdAtUtc);
            """;

        command.Parameters.AddWithValue("$id", place.Id.ToString());
        command.Parameters.AddWithValue("$name", place.Name);
        command.Parameters.AddWithValue("$description", place.Description);
        command.Parameters.AddWithValue("$address", place.Address);
        command.Parameters.AddWithValue("$category", (int)place.Category);
        command.Parameters.AddWithValue("$latitude", place.Latitude);
        command.Parameters.AddWithValue("$longitude", place.Longitude);
        command.Parameters.AddWithValue("$createdAtUtc", place.CreatedAtUtc.ToString("O", CultureInfo.InvariantCulture));

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateAsync(Place place, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(place);
        await EnsureDatabaseInitializedAsync(cancellationToken);

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Places
            SET Name = $name,
                Description = $description,
                Address = $address,
                Category = $category,
                Latitude = $latitude,
                Longitude = $longitude
            WHERE Id = $id;
            """;

        command.Parameters.AddWithValue("$id", place.Id.ToString());
        command.Parameters.AddWithValue("$name", place.Name);
        command.Parameters.AddWithValue("$description", place.Description);
        command.Parameters.AddWithValue("$address", place.Address);
        command.Parameters.AddWithValue("$category", (int)place.Category);
        command.Parameters.AddWithValue("$latitude", place.Latitude);
        command.Parameters.AddWithValue("$longitude", place.Longitude);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseInitializedAsync(cancellationToken);

        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Places WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString());

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static Place MapRowToPlace(SqliteDataReader reader)
    {
        Guid id = Guid.Parse(reader.GetString(0));
        string name = reader.GetString(1);
        string description = reader.GetString(2);
        string address = reader.GetString(3);
        PlaceCategory category = (PlaceCategory)reader.GetInt32(4);
        double latitude = reader.GetDouble(5);
        double longitude = reader.GetDouble(6);
        DateTime createdAtUtc = DateTime.Parse(
            reader.GetString(7),
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind);

        return new Place(id, name, description, address, category, latitude, longitude, createdAtUtc);
    }
}