namespace Museum.REST.Models;

public class HallDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public int Floor { get; set; }
    public int Capacity { get; set; }
}
