namespace SCSIMS2.DTO;

/// <summary>
/// DTO Model
/// </summary>
public class GradeDTO
{
    public int GradeId { get; set; }

    public required string Semester { get; set; }

    public required string ActualGrade { get; set; }

    public decimal GPA { get; set; }

    // Navigation
    public StudentDTO? Student { get; set; }
    public CourseDTO? Course { get; set; }
}
