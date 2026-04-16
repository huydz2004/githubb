using Dapper;
using UniversityManager.Data.DbContext;
using System.Data;

namespace UniversityManager.Data.Repositories;

public class DashboardRepository
{
    private readonly DatabaseConnection _dbConnection;

    public DashboardRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    /// <summary>
    /// Get total number of active students
    /// </summary>
    public async Task<int> GetTotalStudentsAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT COUNT(*) FROM Students WHERE IsActive = 1";
        return await connection.QuerySingleAsync<int>(sql);
    }

    /// <summary>
    /// Get total number of active courses
    /// </summary>
    public async Task<int> GetTotalCoursesAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT COUNT(*) FROM Courses";
        return await connection.QuerySingleAsync<int>(sql);
    }

    /// <summary>
    /// Get total number of active classes (scheduled courses)
    /// </summary>
    public async Task<int> GetTotalClassesAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT COUNT(*) FROM Classes";
        return await connection.QuerySingleAsync<int>(sql);
    }

    /// <summary>
    /// Get total number of enrollments
    /// </summary>
    public async Task<int> GetTotalEnrollmentsAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT COUNT(*) FROM Enrollments";
        return await connection.QuerySingleAsync<int>(sql);
    }

    /// <summary>
    /// Get total number of instructors
    /// </summary>
    public async Task<int> GetTotalInstructorsAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT COUNT(*) FROM Instructors";
        return await connection.QuerySingleAsync<int>(sql);
    }

    /// <summary>
    /// Get total number of departments
    /// </summary>
    public async Task<int> GetTotalDepartmentsAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT COUNT(*) FROM Departments";
        return await connection.QuerySingleAsync<int>(sql);
    }
}

