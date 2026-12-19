using System.ComponentModel.DataAnnotations;

namespace Museum.REST.Models;

public class HallEditDto
{
    [Required]
    public string Name { get; set; } = "";
    public int Floor { get; set; }
    public int Capacity { get; set; }
}
