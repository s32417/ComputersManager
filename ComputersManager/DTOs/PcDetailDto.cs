namespace ComputersManager.DTOs;

public class PcDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public IEnumerable<PcComponentDto> Components { get; set; } = new List<PcComponentDto>();
}
