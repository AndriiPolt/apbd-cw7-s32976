using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstAnnotations.Entities;

public class Component
{
    [Key]
    [Column(TypeName = "char(10)")]
    [StringLength(10)]
    public string Code { get; set; } = null!;

    [Required]
    [MaxLength(300)]
    public string Name { get; set; } = null!;

    [Required]
    public string Description { get; set; } = null!;

    [ForeignKey(nameof(ComponentManufacturer))]
    public int ComponentManufacturersId { get; set; }

    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;

    [ForeignKey(nameof(ComponentType))]
    public int ComponentTypesId { get; set; }

    public ComponentType ComponentType { get; set; } = null!;

    public ICollection<PCComponent> PCComponents { get; set; } = new List<PCComponent>();
}