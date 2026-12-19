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
}
