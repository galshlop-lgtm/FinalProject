using FinalAppGS.Models;

namespace FinalAppGS.ViewModels;

public sealed class LessonsViewModel
{
    public string Heading => "השיעורים הקרובים";
    public IReadOnlyList<Lesson> Lessons { get; } =
        [SampleData.NextLesson, SampleData.PendingLesson];
}
