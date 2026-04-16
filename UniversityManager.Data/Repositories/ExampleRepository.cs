using Dapper;
using UniversityManager.Core.Entities;
using UniversityManager.Data.DbContext;
using System.Data;

namespace UniversityManager.Data.Repositories;

/// <summary>
/// Example repository showing how to use Dapper with DatabaseConnection
/// This is a template - you can delete it once you create your actual repositories
/// </summary>
public class ExampleRepository
{
    private readonly DatabaseConnection _dbConnection;

    public ExampleRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    /// <summary>
    /// Example: Get all departments using Dapper
    /// </summary>
    public async Task<IEnumerable<Department>> GetAllDepartmentsAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT DepartmentID, DepartmentName, DepartmentCode FROM Departments";
        return await connection.QueryAsync<Department>(sql);
    }

    /// <summary>
    /// Example: Get a department by ID
    /// </summary>
    public async Task<Department?> GetDepartmentByIdAsync(int departmentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT DepartmentID, DepartmentName, DepartmentCode FROM Departments WHERE DepartmentID = @DepartmentID";
        return await connection.QueryFirstOrDefaultAsync<Department>(sql, new { DepartmentID = departmentId });
    }

    /// <summary>
    /// Example: Insert a new department
    /// </summary>
    public async Task<int> InsertDepartmentAsync(Department department)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            INSERT INTO Departments (DepartmentName, DepartmentCode) 
            VALUES (@DepartmentName, @DepartmentCode);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        var departmentId = await connection.QuerySingleAsync<int>(sql, new 
        { 
            department.DepartmentName, 
            department.DepartmentCode 
        });
        
        return departmentId;
    }

    /// <summary>
    /// Example: Update a department
    /// </summary>
    public async Task<bool> UpdateDepartmentAsync(Department department)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            UPDATE Departments 
            SET DepartmentName = @DepartmentName, DepartmentCode = @DepartmentCode 
            WHERE DepartmentID = @DepartmentID";
        
        var rowsAffected = await connection.ExecuteAsync(sql, new 
        { 
            department.DepartmentID,
            department.DepartmentName, 
            department.DepartmentCode 
        });
        
        return rowsAffected > 0;
    }

    /// <summary>
    /// Example: Delete a department (soft delete example)
    /// </summary>
    public async Task<bool> DeleteDepartmentAsync(int departmentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "DELETE FROM Departments WHERE DepartmentID = @DepartmentID";
        var rowsAffected = await connection.ExecuteAsync(sql, new { DepartmentID = departmentId });
        return rowsAffected > 0;
    }
}

