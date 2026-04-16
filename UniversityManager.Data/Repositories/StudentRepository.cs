using Dapper;
using UniversityManager.Core.Entities;
using UniversityManager.Core.Interfaces;
using UniversityManager.Data.DbContext;

namespace UniversityManager.Data.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly DatabaseConnection _dbConnection;

    public StudentRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT StudentID, FirstName, LastName, DateOfBirth, Gender, Email, Phone, Address, 
                   DepartmentID, AdmissionDate, IsActive 
            FROM Students 
            ORDER BY LastName, FirstName";
        return await connection.QueryAsync<Student>(sql);
    }

    public async Task<IEnumerable<Student>> GetActiveAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT StudentID, FirstName, LastName, DateOfBirth, Gender, Email, Phone, Address, 
                   DepartmentID, AdmissionDate, IsActive 
            FROM Students 
            WHERE IsActive = 1 
            ORDER BY LastName, FirstName";
        return await connection.QueryAsync<Student>(sql);
    }

    public async Task<Student?> GetByIdAsync(int studentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT StudentID, FirstName, LastName, DateOfBirth, Gender, Email, Phone, Address, 
                   DepartmentID, AdmissionDate, IsActive 
            FROM Students 
            WHERE StudentID = @StudentID";
        return await connection.QueryFirstOrDefaultAsync<Student>(sql, new { StudentID = studentId });
    }

    public async Task<Student?> GetByEmailAsync(string email)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT StudentID, FirstName, LastName, DateOfBirth, Gender, Email, Phone, Address, 
                   DepartmentID, AdmissionDate, IsActive 
            FROM Students 
            WHERE Email = @Email";
        return await connection.QueryFirstOrDefaultAsync<Student>(sql, new { Email = email });
    }

    public async Task<IEnumerable<Student>> GetByDepartmentIdAsync(int departmentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT StudentID, FirstName, LastName, DateOfBirth, Gender, Email, Phone, Address, 
                   DepartmentID, AdmissionDate, IsActive 
            FROM Students 
            WHERE DepartmentID = @DepartmentID AND IsActive = 1 
            ORDER BY LastName, FirstName";
        return await connection.QueryAsync<Student>(sql, new { DepartmentID = departmentId });
    }

    public async Task<int> CreateAsync(Student student)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            INSERT INTO Students (FirstName, LastName, DateOfBirth, Gender, Email, Phone, Address, DepartmentID, AdmissionDate, IsActive) 
            VALUES (@FirstName, @LastName, @DateOfBirth, @Gender, @Email, @Phone, @Address, @DepartmentID, @AdmissionDate, @IsActive);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        return await connection.QuerySingleAsync<int>(sql, new 
        { 
            student.FirstName,
            student.LastName,
            student.DateOfBirth,
            student.Gender,
            student.Email,
            student.Phone,
            student.Address,
            student.DepartmentID,
            student.AdmissionDate,
            student.IsActive
        });
    }

    public async Task<bool> UpdateAsync(Student student)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            UPDATE Students 
            SET FirstName = @FirstName, LastName = @LastName, DateOfBirth = @DateOfBirth, 
                Gender = @Gender, Email = @Email, Phone = @Phone, Address = @Address, 
                DepartmentID = @DepartmentID, AdmissionDate = @AdmissionDate, IsActive = @IsActive 
            WHERE StudentID = @StudentID";
        
        var rowsAffected = await connection.ExecuteAsync(sql, new 
        { 
            student.StudentID,
            student.FirstName,
            student.LastName,
            student.DateOfBirth,
            student.Gender,
            student.Email,
            student.Phone,
            student.Address,
            student.DepartmentID,
            student.AdmissionDate,
            student.IsActive
        });
        
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int studentId)
    {
        // Soft delete
        using var connection = _dbConnection.CreateConnection();
        const string sql = "UPDATE Students SET IsActive = 0 WHERE StudentID = @StudentID";
        var rowsAffected = await connection.ExecuteAsync(sql, new { StudentID = studentId });
        return rowsAffected > 0;
    }

    public async Task<bool> ActivateAsync(int studentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "UPDATE Students SET IsActive = 1 WHERE StudentID = @StudentID";
        var rowsAffected = await connection.ExecuteAsync(sql, new { StudentID = studentId });
        return rowsAffected > 0;
    }

    public async Task<bool> DeactivateAsync(int studentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "UPDATE Students SET IsActive = 0 WHERE StudentID = @StudentID";
        var rowsAffected = await connection.ExecuteAsync(sql, new { StudentID = studentId });
        return rowsAffected > 0;
    }
}

