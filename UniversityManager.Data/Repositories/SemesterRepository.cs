using Dapper;
using UniversityManager.Core.Entities;
using UniversityManager.Core.Interfaces;
using UniversityManager.Data.DbContext;

namespace UniversityManager.Data.Repositories;

public class SemesterRepository : ISemesterRepository
{
    private readonly DatabaseConnection _dbConnection;

    public SemesterRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<IEnumerable<Semester>> GetAllAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT SemesterID, SemesterName, StartDate, EndDate FROM Semesters ORDER BY StartDate DESC";
        return await connection.QueryAsync<Semester>(sql);
    }

    public async Task<Semester?> GetByIdAsync(int semesterId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT SemesterID, SemesterName, StartDate, EndDate FROM Semesters WHERE SemesterID = @SemesterID";
        return await connection.QueryFirstOrDefaultAsync<Semester>(sql, new { SemesterID = semesterId });
    }

    public async Task<Semester?> GetByNameAsync(string semesterName)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT SemesterID, SemesterName, StartDate, EndDate FROM Semesters WHERE SemesterName = @SemesterName";
        return await connection.QueryFirstOrDefaultAsync<Semester>(sql, new { SemesterName = semesterName });
    }

    public async Task<int> CreateAsync(Semester semester)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            INSERT INTO Semesters (SemesterName, StartDate, EndDate) 
            VALUES (@SemesterName, @StartDate, @EndDate);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        return await connection.QuerySingleAsync<int>(sql, new 
        { 
            semester.SemesterName,
            semester.StartDate,
            semester.EndDate
        });
    }

    public async Task<bool> UpdateAsync(Semester semester)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            UPDATE Semesters 
            SET SemesterName = @SemesterName, StartDate = @StartDate, EndDate = @EndDate 
            WHERE SemesterID = @SemesterID";
        
        var rowsAffected = await connection.ExecuteAsync(sql, new 
        { 
            semester.SemesterID,
            semester.SemesterName,
            semester.StartDate,
            semester.EndDate
        });
        
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int semesterId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "DELETE FROM Semesters WHERE SemesterID = @SemesterID";
        var rowsAffected = await connection.ExecuteAsync(sql, new { SemesterID = semesterId });
        return rowsAffected > 0;
    }
}

