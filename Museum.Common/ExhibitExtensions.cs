namespace Museum.Common;

public static class ExhibitExtensions
{
    // метод розширення
    public static string GetCentury(this Exhibit exhibit)
    {
        return $"{(exhibit.Year - 1) / 100 + 1} століття";
    }
}
