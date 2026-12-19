namespace Museum.Common;

public class Sculpture : Exhibit
{
    public string Sculptor { get; set; } = "";
    public string Material { get; set; } = "";
    public double Weight { get; set; }

    // конструктор
    public Sculpture() { }

    public override string ToString()
    {
        return $"Скульптура \"{Title}\", {Sculptor}, {Year} р., {Material}, {Weight} кг, {Price} грн";
    }

    // статичний метод
    public static Sculpture CreateNew()
    {
        int number = Random.Shared.Next(1, 10000);
        return new Sculpture
        {
            Title = $"Скульптура {number}",
            Sculptor = $"Скульптор {Random.Shared.Next(1, 100)}",
            Year = Random.Shared.Next(1600, 2026),
            Material = "бронза",
            Weight = Random.Shared.Next(1, 1000),
            Price = Random.Shared.Next(1000, 500000)
        };
    }
}
