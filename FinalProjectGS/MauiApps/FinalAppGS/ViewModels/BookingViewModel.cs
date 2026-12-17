using FinalAppGS.Models;

namespace FinalAppGS.ViewModels;

public sealed class BookingViewModel
{
    public string Heading => "בחירת מועד לשיעור";
    public Teacher Teacher => SampleData.MathTeacher;
    public string Day => "יום רביעי";
    public string Time => "15:30";
    public string Note => "זהו מועד לדוגמה. לא תישלח בקשה למורה.";
}
