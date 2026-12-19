namespace Museum.Infrastructure.Models;

public class PaintingModel : ExhibitModel
{
    public string Artist { get; set; } = "";
    public string Technique { get; set; } = "";
    public double Width { get; set; }
    public double Height { get; set; }
}
