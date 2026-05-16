namespace CodeFirstAnnotations.DTOs;

public class GetPcComponentsDto
{
    public string ComponentName { get; set; } = null!;

    public string ComponentType { get; set; } = null!;

    public string Manufacturer { get; set; } = null!;

    public int Amount { get; set; }
}