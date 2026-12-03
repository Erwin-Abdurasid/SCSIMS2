namespace SCSIMS2.API.Models;

/// <summary>
/// API Model
/// </summary>
public class Enrollment
{
    [Key]
    public int EnrollmentId { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    [Required]
    public required string Semester { get; set; }

    [Required]
    public required string Status { get; set; }

    // Navigation
    public Student? Student { get; set; }
    public Course? Course { get; set; }
}
