namespace HykysWeb.Data;

/// <summary>Time spans written out in Czech.</summary>
public static class CzechTime
{
    public static string Between(DateOnly from, DateOnly to)
    {
        var months = (to.Year - from.Year) * 12 + to.Month - from.Month - (to.Day < from.Day ? 1 : 0);
        if (months < 1)
        {
            return Plural(Math.Max(to.DayNumber - from.DayNumber, 1), "den", "dny", "dní");
        }

        var years = months / 12;
        months %= 12;

        var yearText = Plural(years, "rok", "roky", "let");
        var monthText = Plural(months, "měsíc", "měsíce", "měsíců");

        return (years, months) switch
        {
            (0, _) => monthText,
            (_, 0) => yearText,
            _ => $"{yearText} a {monthText}"
        };
    }

    public static string Ago(DateOnly date, DateOnly today) => (today.DayNumber - date.DayNumber) switch
    {
        <= 0 => "dnes",
        1 => "včera",
        < 30 and var days => $"před {days} dny",
        _ => date.ToString("d. M. yyyy")
    };

    public static string Plural(int count, string one, string few, string many) =>
        $"{count} {count switch { 1 => one, >= 2 and <= 4 => few, _ => many }}";
}
