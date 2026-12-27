using Models;

namespace Services
{
    // החוזה של שירות בסיס הנתונים: מה האפליקציה יודעת לעשות, בלי לחשוף איך זה מתבצע
    public interface IDatabaseService
    {
        Task InitializeAsync();

        // הרשמה והתחברות: פתוח גם לאורח
        Task<User> GetUserAsync(string username);
        Task<bool> RegisterUserAsync(User user);
        Task<User> ValidateUserAsync(string username, string password);
        Task<bool> DoesUserExistAsync(string username);

        // הפרופיל האישי: כל משתמש מחובר, רק על החשבון שלו
        Task<bool> UpdateUserDetailsAsync(int userId, string username, string email);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);

        // ניהול משתמשים: מנהל בלבד
        Task<List<User>> GetAllUsersAsync();
        Task<bool> UpdateUserRoleAsync(int userId, string role);
        Task<bool> SetUserBlockedAsync(int userId, bool isBlocked);
        Task<bool> DeleteUserAsync(int userId);

        // פעולות CRUD למורים: משתמש מחובר
        Task<List<Teacher>> GetTeachersAsync(int userId);
        Task<Teacher> GetTeacherByIdAsync(int id);
        Task<int> SaveTeacherAsync(Teacher teacher);
        Task<int> DeleteTeacherAsync(Teacher teacher);

        // פעולות CRUD לשיעורים: משתמש מחובר
        Task<List<Lesson>> GetLessonsByTeacherAsync(int teacherId);
        Task<Lesson> GetLessonByIdAsync(int id);
        Task<int> SaveLessonAsync(Lesson lesson);
        Task<int> DeleteLessonAsync(Lesson lesson);
    }
}
