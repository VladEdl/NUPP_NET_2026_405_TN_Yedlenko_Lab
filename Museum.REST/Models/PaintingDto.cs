namespace Museum.REST.Models;

public class PaintingDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string Artist { get; set; } = "";
    public int Year { get; set; }
    public string Technique { get; set; } = "";
    public double Width { get; set; }
    public double Height { get; set; }
    public double Price { get; set; }
    public Guid HallId { get; set; }
}
