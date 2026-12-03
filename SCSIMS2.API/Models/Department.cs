namespace SCSIMS2.API.Models;

/// <summary>
/// API Model
/// </summary>
public class Department
{
    [Key]
    public int DepartmentId { get; set; }

    [Required]
    public required string DepartmentName { get; set; }

    [Required]
    public required string DepartmentHead { get; set; }
}
