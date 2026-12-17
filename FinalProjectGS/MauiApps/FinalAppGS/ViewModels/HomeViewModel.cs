using FinalAppGS.Models;

namespace FinalAppGS.ViewModels;

public sealed class HomeViewModel
{
    public string Heading => "השיעור הבא שלי";
    public Lesson NextLesson => SampleData.NextLesson;
}
