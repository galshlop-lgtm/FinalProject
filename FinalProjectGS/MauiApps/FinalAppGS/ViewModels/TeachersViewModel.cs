using FinalAppGS.Models;

namespace FinalAppGS.ViewModels;

public sealed class TeachersViewModel
{
    public string Heading => "עם מי אני לומד?";
    public IReadOnlyList<Teacher> Teachers { get; } =
        [SampleData.MathTeacher, SampleData.EnglishTeacher];
}
