using Dapper;
using UniversityManager.Core.Entities;
using UniversityManager.Core.Interfaces;
using UniversityManager.Data.DbContext;

namespace UniversityManager.Data.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly DatabaseConnection _dbConnection;

    public DepartmentRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT DepartmentID, DepartmentName, DepartmentCode FROM Departments ORDER BY DepartmentName";
        return await connection.QueryAsync<Department>(sql);
    }

    public async Task<Department?> GetByIdAsync(int departmentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT DepartmentID, DepartmentName, DepartmentCode FROM Departments WHERE DepartmentID = @DepartmentID";
        return await connection.QueryFirstOrDefaultAsync<Department>(sql, new { DepartmentID = departmentId });
    }

    public async Task<Department?> GetByCodeAsync(string departmentCode)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT DepartmentID, DepartmentName, DepartmentCode FROM Departments WHERE DepartmentCode = @DepartmentCode";
        return await connection.QueryFirstOrDefaultAsync<Department>(sql, new { DepartmentCode = departmentCode });
    }

    public async Task<int> CreateAsync(Department department)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            INSERT INTO Departments (DepartmentName, DepartmentCode) 
            VALUES (@DepartmentName, @DepartmentCode);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        return await connection.QuerySingleAsync<int>(sql, new 
        { 
            department.DepartmentName, 
            department.DepartmentCode 
        });
    }

    public async Task<bool> UpdateAsync(Department department)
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

    public async Task<bool> DeleteAsync(int departmentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "DELETE FROM Departments WHERE DepartmentID = @DepartmentID";
        var rowsAffected = await connection.ExecuteAsync(sql, new { DepartmentID = departmentId });
        return rowsAffected > 0;
    }
}

