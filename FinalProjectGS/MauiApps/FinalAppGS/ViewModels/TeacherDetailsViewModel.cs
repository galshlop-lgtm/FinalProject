using FinalAppGS.Models;

namespace FinalAppGS.ViewModels;

public sealed class TeacherDetailsViewModel
{
    public Teacher Teacher => SampleData.MathTeacher;
    public string Duration => $"{Teacher.LessonMinutes} דקות";
}
