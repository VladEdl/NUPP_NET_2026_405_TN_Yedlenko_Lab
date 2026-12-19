namespace Museum.Common;

public class Painting : Exhibit
{
    public string Artist { get; set; } = "";
    public string Technique { get; set; } = "";
    public double Width { get; set; }
    public double Height { get; set; }

    // конструктор
    public Painting() { }

    // метод
    public double GetArea()
    {
        return Width * Height;
    }

    public override string ToString()
    {
        return $"Картина \"{Title}\", {Artist}, {Year} р., {Technique}, {Width}x{Height} см, {Price} грн";
    }

    // статичний метод
    public static Painting CreateNew()
    {
        int number = Random.Shared.Next(1, 10000);
        return new Painting
        {
            Title = $"Картина {number}",
            Artist = $"Художник {Random.Shared.Next(1, 100)}",
            Year = Random.Shared.Next(1600, 2026),
            Technique = "олія",
            Width = Random.Shared.Next(20, 300),
            Height = Random.Shared.Next(20, 300),
            Price = Random.Shared.Next(1000, 500000)
        };
    }
}
