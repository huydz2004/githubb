using Dapper;
using UniversityManager.Core.Entities;
using UniversityManager.Core.Interfaces;
using UniversityManager.Data.DbContext;

namespace UniversityManager.Data.Repositories;

public class InstructorRepository : IInstructorRepository
{
    private readonly DatabaseConnection _dbConnection;

    public InstructorRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<IEnumerable<Instructor>> GetAllAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT InstructorID, FirstName, LastName, Email, Phone, DepartmentID 
            FROM Instructors 
            ORDER BY LastName, FirstName";
        return await connection.QueryAsync<Instructor>(sql);
    }

    public async Task<Instructor?> GetByIdAsync(int instructorId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT InstructorID, FirstName, LastName, Email, Phone, DepartmentID 
            FROM Instructors 
            WHERE InstructorID = @InstructorID";
        return await connection.QueryFirstOrDefaultAsync<Instructor>(sql, new { InstructorID = instructorId });
    }

    public async Task<Instructor?> GetByEmailAsync(string email)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT InstructorID, FirstName, LastName, Email, Phone, DepartmentID 
            FROM Instructors 
            WHERE Email = @Email";
        return await connection.QueryFirstOrDefaultAsync<Instructor>(sql, new { Email = email });
    }

    public async Task<IEnumerable<Instructor>> GetByDepartmentIdAsync(int departmentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT InstructorID, FirstName, LastName, Email, Phone, DepartmentID 
            FROM Instructors 
            WHERE DepartmentID = @DepartmentID 
            ORDER BY LastName, FirstName";
        return await connection.QueryAsync<Instructor>(sql, new { DepartmentID = departmentId });
    }

    public async Task<int> CreateAsync(Instructor instructor)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            INSERT INTO Instructors (FirstName, LastName, Email, Phone, DepartmentID) 
            VALUES (@FirstName, @LastName, @Email, @Phone, @DepartmentID);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        return await connection.QuerySingleAsync<int>(sql, new 
        { 
            instructor.FirstName,
            instructor.LastName,
            instructor.Email,
            instructor.Phone,
            instructor.DepartmentID
        });
    }

    public async Task<bool> UpdateAsync(Instructor instructor)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            UPDATE Instructors 
            SET FirstName = @FirstName, LastName = @LastName, Email = @Email, 
                Phone = @Phone, DepartmentID = @DepartmentID 
            WHERE InstructorID = @InstructorID";
        
        var rowsAffected = await connection.ExecuteAsync(sql, new 
        { 
            instructor.InstructorID,
            instructor.FirstName,
            instructor.LastName,
            instructor.Email,
            instructor.Phone,
            instructor.DepartmentID
        });
        
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int instructorId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "DELETE FROM Instructors WHERE InstructorID = @InstructorID";
        var rowsAffected = await connection.ExecuteAsync(sql, new { InstructorID = instructorId });
        return rowsAffected > 0;
    }
}

