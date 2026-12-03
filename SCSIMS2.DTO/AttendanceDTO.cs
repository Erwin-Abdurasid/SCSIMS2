namespace SCSIMS2.DTO;

/// <summary>
/// DTO Model
/// </summary>
public class AttendanceDTO
{
    public int AttendanceId { get; set; }

    public int StudentId { get; set; }

    public int? CourseId { get; set; }

    public DateTime Date { get; set; }

    public required string Status { get; set; }

    // Navigation
    public StudentDTO? Student { get; set; }
    public CourseDTO? Course { get; set; }
}
