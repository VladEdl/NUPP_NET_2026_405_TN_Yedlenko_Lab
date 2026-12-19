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
}
