namespace SCSIMS2.API.Models;

/// <summary>
/// API Model
/// </summary>
public class Degree
{
    [Key]
    public int DegreeId { get; set; }

    public int? DepartmentId { get; set; }

    [Required]
    public required string DegreeName { get; set; }

    [Required]
    public required string DegreeAbbr { get; set; }

    [Required]
    public required string Description { get; set; }

    [Required]
    public required string DegreeType { get; set; }

    [Required]
    public required string RequiredCredits { get; set; }

    [Required]
    public int Duration { get; set; }

    // Navigation
    public Department? Department { get; set; }
}
