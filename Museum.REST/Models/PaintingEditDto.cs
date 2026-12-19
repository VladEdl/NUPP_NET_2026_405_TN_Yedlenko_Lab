using System.ComponentModel.DataAnnotations;

namespace Museum.REST.Models;

public class PaintingEditDto
{
    [Required]
    public string Title { get; set; } = "";
    [Required]
    public string Artist { get; set; } = "";
    public int Year { get; set; }
    [Required]
    public string Technique { get; set; } = "";
    public double Width { get; set; }
    public double Height { get; set; }
    public double Price { get; set; }
    public Guid HallId { get; set; }
}
