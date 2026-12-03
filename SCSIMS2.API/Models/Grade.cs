namespace SCSIMS2.API.Models;

/// <summary>
/// API Model
/// </summary>
public class Grade
{
    [Key]
    public int GradeId { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    [Required]
    public required string Semester { get; set; }

    [Required]
    [StringLength(2, ErrorMessage = "Grade cannot be longer than 2 characters.")]
    public required string ActualGrade { get; set; }

    [Range(0.0, 4.0, ErrorMessage = "GPA must be between 0.0 and 4.0.")]
    public decimal GPA { get; set; }

    // Navigation
    public Student? Student { get; set; }
    public Course? Course { get; set; }
}
