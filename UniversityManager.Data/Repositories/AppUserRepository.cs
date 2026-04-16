using Dapper;
using UniversityManager.Core.Entities;
using UniversityManager.Data.DbContext;
using System.Data;

namespace UniversityManager.Data.Repositories;

public class AppUserRepository
{
    private readonly DatabaseConnection _dbConnection;

    public AppUserRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    /// <summary>
    /// Get user by username
    /// </summary>
    public async Task<AppUser?> GetByUsernameAsync(string username)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT UserID, Username, PasswordHash, Role 
            FROM AppUsers 
            WHERE Username = @Username";
        
        return await connection.QueryFirstOrDefaultAsync<AppUser>(sql, new { Username = username });
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    public async Task<AppUser?> GetByIdAsync(int userId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT UserID, Username, PasswordHash, Role 
            FROM AppUsers 
            WHERE UserID = @UserID";
        
        return await connection.QueryFirstOrDefaultAsync<AppUser>(sql, new { UserID = userId });
    }
}

