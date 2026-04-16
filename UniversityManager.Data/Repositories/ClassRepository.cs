using Dapper;
using UniversityManager.Core.Entities;
using UniversityManager.Core.Interfaces;
using UniversityManager.Data.DbContext;

namespace UniversityManager.Data.Repositories;

public class ClassRepository : IClassRepository
{
    private readonly DatabaseConnection _dbConnection;

    public ClassRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<IEnumerable<Class>> GetAllAsync()
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT ClassID, CourseID, InstructorID, SemesterID, RoomNumber, ScheduleTime 
            FROM Classes 
            ORDER BY ClassID";
        return await connection.QueryAsync<Class>(sql);
    }

    public async Task<Class?> GetByIdAsync(int classId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT ClassID, CourseID, InstructorID, SemesterID, RoomNumber, ScheduleTime 
            FROM Classes 
            WHERE ClassID = @ClassID";
        return await connection.QueryFirstOrDefaultAsync<Class>(sql, new { ClassID = classId });
    }

    public async Task<IEnumerable<Class>> GetByCourseIdAsync(int courseId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT ClassID, CourseID, InstructorID, SemesterID, RoomNumber, ScheduleTime 
            FROM Classes 
            WHERE CourseID = @CourseID 
            ORDER BY ClassID";
        return await connection.QueryAsync<Class>(sql, new { CourseID = courseId });
    }

    public async Task<IEnumerable<Class>> GetByInstructorIdAsync(int instructorId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT ClassID, CourseID, InstructorID, SemesterID, RoomNumber, ScheduleTime 
            FROM Classes 
            WHERE InstructorID = @InstructorID 
            ORDER BY ClassID";
        return await connection.QueryAsync<Class>(sql, new { InstructorID = instructorId });
    }

    public async Task<IEnumerable<Class>> GetBySemesterIdAsync(int semesterId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            SELECT ClassID, CourseID, InstructorID, SemesterID, RoomNumber, ScheduleTime 
            FROM Classes 
            WHERE SemesterID = @SemesterID 
            ORDER BY ClassID";
        return await connection.QueryAsync<Class>(sql, new { SemesterID = semesterId });
    }

    public async Task<int> CreateAsync(Class classEntity)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            INSERT INTO Classes (CourseID, InstructorID, SemesterID, RoomNumber, ScheduleTime) 
            VALUES (@CourseID, @InstructorID, @SemesterID, @RoomNumber, @ScheduleTime);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        return await connection.QuerySingleAsync<int>(sql, new 
        { 
            classEntity.CourseID,
            classEntity.InstructorID,
            classEntity.SemesterID,
            classEntity.RoomNumber,
            classEntity.ScheduleTime
        });
    }

    public async Task<bool> UpdateAsync(Class classEntity)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = @"
            UPDATE Classes 
            SET CourseID = @CourseID, InstructorID = @InstructorID, SemesterID = @SemesterID, 
                RoomNumber = @RoomNumber, ScheduleTime = @ScheduleTime 
            WHERE ClassID = @ClassID";
        
        var rowsAffected = await connection.ExecuteAsync(sql, new 
        { 
            classEntity.ClassID,
            classEntity.CourseID,
            classEntity.InstructorID,
            classEntity.SemesterID,
            classEntity.RoomNumber,
            classEntity.ScheduleTime
        });
        
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int classId)
    {
        using var connection = _dbConnection.CreateConnection();
        const string sql = "DELETE FROM Classes WHERE ClassID = @ClassID";
        var rowsAffected = await connection.ExecuteAsync(sql, new { ClassID = classId });
        return rowsAffected > 0;
    }
}

