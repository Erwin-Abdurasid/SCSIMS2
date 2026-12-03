namespace SCSIMS2.DTO;

/// <summary>
/// DTO Model
/// </summary>
public class DegreeDTO
{
    public int DegreeId { get; set; }

    public int? DepartmentId { get; set; }

    public required string DegreeName { get; set; }

    public required string DegreeAbbr { get; set; }

    public required string Description { get; set; }

    public required string DegreeType { get; set; }

    public required string RequiredCredits { get; set; }

    public int Duration { get; set; }
}
