namespace SCSIMS2.API.Models;

/// <summary>
/// API Model
/// </summary>
public class Attendance
{
    [Key]
    public int AttendanceId { get; set; }

    [Required]
    public int StudentId { get; set; }

    public int? CourseId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime Date { get; set; }

    [Required]
    public required string Status { get; set; }

    // Navigation
    public Student? Student { get; set; }
    public Course? Course { get; set; }
}
