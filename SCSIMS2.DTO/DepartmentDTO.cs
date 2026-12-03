namespace SCSIMS2.DTO;

/// <summary>
/// DTO Model
/// </summary>
public class DepartmentDTO
{
    public int DepartmentId { get; set; }

    public required string DepartmentName { get; set; }

    public required string DepartmentHead { get; set; }
}
