using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace Application.Models.Context;

public class DbContext : IDbContext
{
    private readonly string _connectionString;

    public DbContext(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("SqliteConnection")!;
    }

    public IDbConnection CreateConnection()
        => new SqliteConnection(_connectionString);
}