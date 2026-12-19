namespace Museum.Infrastructure.Models;

public class HallModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public int Floor { get; set; }
    public int Capacity { get; set; }

    public List<ExhibitModel> Exhibits { get; set; } = new();
}
