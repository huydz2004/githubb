using Microsoft.Data.SqlClient;
using System.Data;

namespace UniversityManager.Data.DbContext;

public class DatabaseConnection
{
    private readonly string _connectionString;

    /// <summary>
    /// Initializes a new instance with a connection string
    /// </summary>
    public DatabaseConnection(string connectionString)
    {
        _connectionString = connectionString 
            ?? throw new ArgumentNullException(nameof(connectionString));
    }

    /// <summary>
    /// Creates and returns a new SQL connection
    /// </summary>
    public IDbConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }

    /// <summary>
    /// Tests the database connection asynchronously
    /// </summary>
    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            using var connection = CreateConnection();
            if (connection is SqlConnection sqlConnection)
            {
                await sqlConnection.OpenAsync();
            }
            else
            {
                connection.Open();
            }
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Tests the database connection synchronously
    /// </summary>
    public bool TestConnection()
    {
        try
        {
            using var connection = CreateConnection();
            connection.Open();
            return true;
        }
        catch
        {
            return false;
        }
    }
}

