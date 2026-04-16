using Dapper;
using UniversityManager.Core.Entities;
using UniversityManager.Core.DTOs;
using UniversityManager.Core.Interfaces;
using UniversityManager.Data.DbContext;

namespace UniversityManager.Data.Repositories;

public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly DatabaseConnection _dbConnection;

    public EnrollmentRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<IEnumerable<Enrollment>> GetAllAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT EnrollmentID, StudentID, ClassID, EnrollmentDate, Grade 
            FROM Enrollments 
            ORDER BY EnrollmentDate DESC";
        return await connection.QueryAsync<Enrollment>(sql);
    }

    public async Task<Enrollment?> GetByIdAsync(int enrollmentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT EnrollmentID, StudentID, ClassID, EnrollmentDate, Grade 
            FROM Enrollments 
            WHERE EnrollmentID = @EnrollmentID";
        return await connection.QueryFirstOrDefaultAsync<Enrollment>(sql, new { EnrollmentID = enrollmentId });
    }

    public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT EnrollmentID, StudentID, ClassID, EnrollmentDate, Grade 
            FROM Enrollments 
            WHERE StudentID = @StudentID 
            ORDER BY EnrollmentDate DESC";
        return await connection.QueryAsync<Enrollment>(sql, new { StudentID = studentId });
    }

    public async Task<IEnumerable<Enrollment>> GetByClassIdAsync(int classId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT EnrollmentID, StudentID, ClassID, EnrollmentDate, Grade 
            FROM Enrollments 
            WHERE ClassID = @ClassID 
            ORDER BY EnrollmentDate";
        return await connection.QueryAsync<Enrollment>(sql, new { ClassID = classId });
    }

    public async Task<Enrollment?> GetByStudentAndClassAsync(int studentId, int classId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT EnrollmentID, StudentID, ClassID, EnrollmentDate, Grade 
            FROM Enrollments 
            WHERE StudentID = @StudentID AND ClassID = @ClassID";
        return await connection.QueryFirstOrDefaultAsync<Enrollment>(sql, new 
        { 
            StudentID = studentId, 
            ClassID = classId 
        });
    }

    public async Task<IEnumerable<StudentEnrollmentDTO>> GetStudentEnrollmentsAsync(int studentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT 
                e.EnrollmentID,
                s.FirstName + ' ' + s.LastName AS StudentName,
                c.CourseName,
                c.CourseCode,
                i.LastName AS InstructorName,
                e.Grade,
                sem.SemesterName
            FROM Enrollments e
            JOIN Students s ON e.StudentID = s.StudentID
            JOIN Classes cl ON e.ClassID = cl.ClassID
            JOIN Courses c ON cl.CourseID = c.CourseID
            JOIN Instructors i ON cl.InstructorID = i.InstructorID
            JOIN Semesters sem ON cl.SemesterID = sem.SemesterID
            WHERE e.StudentID = @StudentID
            ORDER BY sem.StartDate DESC, c.CourseCode";
        
        return await connection.QueryAsync<StudentEnrollmentDTO>(sql, new { StudentID = studentId });
    }

    public async Task<int> CreateAsync(Enrollment enrollment)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            INSERT INTO Enrollments (StudentID, ClassID, EnrollmentDate, Grade) 
            VALUES (@StudentID, @ClassID, @EnrollmentDate, @Grade);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        return await connection.QuerySingleAsync<int>(sql, new 
        { 
            enrollment.StudentID,
            enrollment.ClassID,
            enrollment.EnrollmentDate,
            enrollment.Grade
        });
    }

    public async Task<bool> UpdateAsync(Enrollment enrollment)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            UPDATE Enrollments 
            SET StudentID = @StudentID, ClassID = @ClassID, EnrollmentDate = @EnrollmentDate, Grade = @Grade 
            WHERE EnrollmentID = @EnrollmentID";
        
        var rowsAffected = await connection.ExecuteAsync(sql, new 
        { 
            enrollment.EnrollmentID,
            enrollment.StudentID,
            enrollment.ClassID,
            enrollment.EnrollmentDate,
            enrollment.Grade
        });
        
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateGradeAsync(int enrollmentId, decimal grade)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "UPDATE Enrollments SET Grade = @Grade WHERE EnrollmentID = @EnrollmentID";
        var rowsAffected = await connection.ExecuteAsync(sql, new 
        { 
            EnrollmentID = enrollmentId, 
            Grade = grade 
        });
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int enrollmentId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "DELETE FROM Enrollments WHERE EnrollmentID = @EnrollmentID";
        var rowsAffected = await connection.ExecuteAsync(sql, new { EnrollmentID = enrollmentId });
        return rowsAffected > 0;
    }
}

