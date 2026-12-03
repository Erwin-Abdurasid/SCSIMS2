namespace SCSIMS2.DTO;

/// <summary>
/// DTO Model
/// </summary>
public class CourseDTO
{
    public int CourseId { get; set; }

    public int? DegreeId { get; set; }

    public int? DepartmentId { get; set; }

    public required string CourseName { get; set; }

    public int CourseCode { get; set; }

    public required string Credits { get; set; }

    // Navigation
    public ICollection<EnrollmentDTO>? Enrollments { get; set; }
    public ICollection<AttendanceDTO>? Attendances { get; set; }
    public ICollection<GradeDTO>? Grades { get; set; }
    public DegreeDTO? Degree { get; set; }
    public DepartmentDTO? Department { get; set; }
}
