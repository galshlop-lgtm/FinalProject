using FinalAppGS.Models;

namespace FinalAppGS.Services;

public interface IDatabaseService
{
    Task InitializeAsync();

    // ניהול משתמשים
    Task<User?> GetUserAsync(string username);
    Task<bool> RegisterUserAsync(User user, string password);
    Task<User?> ValidateUserAsync(string username, string password);
    Task<bool> DoesUserExistAsync(string username);

    // פעולות CRUD למורים
    Task<List<Teacher>> GetTeachersAsync(int userId);
    Task<Teacher?> GetTeacherByIdAsync(int id);
    Task<int> SaveTeacherAsync(Teacher teacher);
    Task<int> DeleteTeacherAsync(Teacher teacher);

    // פעולות CRUD לשיעורים
    Task<List<Lesson>> GetLessonsByTeacherAsync(int teacherId);
    Task<Lesson?> GetLessonByIdAsync(int id);
    Task<int> SaveLessonAsync(Lesson lesson);
    Task<int> DeleteLessonAsync(Lesson lesson);
}
