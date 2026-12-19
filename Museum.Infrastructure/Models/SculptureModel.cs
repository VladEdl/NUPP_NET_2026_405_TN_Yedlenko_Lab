namespace Museum.Infrastructure.Models;

public class SculptureModel : ExhibitModel
{
    public string Sculptor { get; set; } = "";
    public string Material { get; set; } = "";
    public double Weight { get; set; }
}
