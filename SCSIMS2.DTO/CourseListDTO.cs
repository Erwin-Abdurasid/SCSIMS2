namespace SCSIMS2.DTO;

/// <summary>
/// DTO Model
/// </summary>
public class CourseListDTO
{
    public int CourseId { get; set; }

    public required string CourseName { get; set; }

    public int CourseCode { get; set; }

    public required string Credits { get; set; }
}
