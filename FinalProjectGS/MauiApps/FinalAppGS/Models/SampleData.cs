namespace FinalAppGS.Models;

// נתונים קבועים להדגמת המסכים בלבד.
internal static class SampleData
{
    public static Teacher MathTeacher { get; } = new("נועה לוי", "מתמטיקה", "5 שנות הוראה", 60);
    public static Teacher EnglishTeacher { get; } = new("יואב כהן", "אנגלית", "3 שנות הוראה", 45);

    public static Lesson NextLesson { get; } = new(MathTeacher, "יום ראשון", "16:00", "מאושר");
    public static Lesson PendingLesson { get; } = new(EnglishTeacher, "יום שלישי", "17:30", "ממתין לאישור");
}
