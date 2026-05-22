namespace PJATK_APBD_EFCORECODEFIRST.Entities;

public class Component
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int ComponentManufacturersId { get; set; }
    public int ComponentTypesId { get; set; }

    public virtual ComponentManufacturer Manufacturer { get; set; } = null!;
    public virtual ComponentType Type { get; set; } = null!;
    public virtual ICollection<PCComponent> PCComponents { get; set; } = new List<PCComponent>();
}