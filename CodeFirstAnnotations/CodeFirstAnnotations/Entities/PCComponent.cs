using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirstAnnotations.Entities;

public class PCComponent
{
    [ForeignKey(nameof(PC))]
    public int PCId { get; set; }

    public PC PC { get; set; } = null!;

    [ForeignKey(nameof(Component))]
    [Column(TypeName = "char(10)")]
    public string ComponentCode { get; set; } = null!;

    public Component Component { get; set; } = null!;

    public int Amount { get; set; }
}