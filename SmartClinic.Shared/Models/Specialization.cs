using System.ComponentModel.DataAnnotations;

namespace SmartClinic.Shared.Models;

public class Specialization
{
    [Key]
    public int SpecializationId { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
