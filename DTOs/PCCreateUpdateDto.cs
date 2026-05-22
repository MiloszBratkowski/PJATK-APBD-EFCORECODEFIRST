namespace PJATK_APBD_EFCORECODEFIRST.DTOs;

public class PCCreateUpdateDto
{
    public string Name { get; set; } = null!;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
}