namespace ComputersManagementAPI.DTOs;

public class PCDetailsResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public List<PCComponentDto> Components { get; set; } = new List<PCComponentDto>();
}