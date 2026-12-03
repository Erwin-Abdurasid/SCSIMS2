namespace SCSIMS2.DTO;

/// <summary>
/// DTO Model
/// </summary>
public class EnrollmentDTO
{
    public int EnrollmentId { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public required string Semester { get; set; }

    public required string Status { get; set; }

    // Navigation
    public StudentDTO? Student { get; set; }
    public CourseDTO? Course { get; set; }
}
