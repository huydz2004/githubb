using Dapper;
using UniversityManager.Core.Entities;
using UniversityManager.Core.Interfaces;
using UniversityManager.Data.DbContext;

namespace UniversityManager.Data.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly DatabaseConnection _dbConnection;

    public CourseRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<IEnumerable<Course>> GetAllAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT CourseID, CourseName, CourseCode, Credits, DepartmentID FROM Courses ORDER BY CourseCode";
        return await connection.QueryAsync<Course>(sql);
    }

    public async Task<Course?> GetByIdAsync(int courseId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT CourseID, CourseName, CourseCode, Credits, DepartmentID FROM Courses WHERE CourseID = @CourseID";
        return await connection.QueryFirstOrDefaultAsync<Course>(sql, new { CourseID = courseId });
    }

    public async Task<Course?> GetByCodeAsync(string courseCode)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT CourseID, CourseName, CourseCode, Credits, DepartmentID FROM Courses WHERE CourseCode = @CourseCode";
        return await connection.QueryFirstOrDefaultAsync<Course>(sql, new { CourseCode = courseCode });
    }

    public async Task<IEnumerable<Course>> GetByDepartmentIdAsync(int departmentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "SELECT CourseID, CourseName, CourseCode, Credits, DepartmentID FROM Courses WHERE DepartmentID = @DepartmentID ORDER BY CourseCode";
        return await connection.QueryAsync<Course>(sql, new { DepartmentID = departmentId });
    }

    public async Task<int> CreateAsync(Course course)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            INSERT INTO Courses (CourseName, CourseCode, Credits, DepartmentID) 
            VALUES (@CourseName, @CourseCode, @Credits, @DepartmentID);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        return await connection.QuerySingleAsync<int>(sql, new 
        { 
            course.CourseName,
            course.CourseCode,
            course.Credits,
            course.DepartmentID
        });
    }

    public async Task<bool> UpdateAsync(Course course)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            UPDATE Courses 
            SET CourseName = @CourseName, CourseCode = @CourseCode, Credits = @Credits, DepartmentID = @DepartmentID 
            WHERE CourseID = @CourseID";
        
        var rowsAffected = await connection.ExecuteAsync(sql, new 
        { 
            course.CourseID,
            course.CourseName,
            course.CourseCode,
            course.Credits,
            course.DepartmentID
        });
        
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int courseId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "DELETE FROM Courses WHERE CourseID = @CourseID";
        var rowsAffected = await connection.ExecuteAsync(sql, new { CourseID = courseId });
        return rowsAffected > 0;
    }
}

