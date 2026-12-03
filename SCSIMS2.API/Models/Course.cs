namespace SCSIMS2.API.Models;

/// <summary>
/// API Model
/// </summary>
public class Course
{
    [Key]
    public int CourseId { get; set; }

    public int? DegreeId { get; set; }

    public int? DepartmentId { get; set; }

    [Required]
    public required string CourseName { get; set; }

    [Required]
    public int CourseCode { get; set; }

    [Required]
    public required string Credits { get; set; }

    // Navigation
    public ICollection<Enrollment>? Enrollments { get; set; }
    public ICollection<Attendance>? Attendances { get; set; }
    public ICollection<Grade>? Grades { get; set; }
    public Degree? Degree { get; set; }
    public Department? Department { get; set; }
}
