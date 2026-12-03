namespace SCSIMS2.API.Models;

/// <summary>
/// API Model
/// </summary>
public class Student
{
    [Key]
    public int StudentId { get; set; }

    public int? DegreeId { get; set; }

    [Required]
    public required string FirstName { get; set; }

    [Required]
    public required string LastName { get; set; }

    [Required]
    public bool Gender { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime DOB { get; set; }

    [Required]
    public required string PhoneNumber { get; set; }

    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    public required string Address { get; set; }

    [Required]
    public required string GuardianName { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime AdmissionDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy}", ApplyFormatInEditMode = true)]
    public DateTime CurrentYear { get; set; }

    // Navigation
    public ICollection<Enrollment>? Enrollments { get; set; }
    public ICollection<Attendance>? Attendances { get; set; }
    public ICollection<Grade>? Grades { get; set; }
    public ICollection<Fee>? Fees { get; set; }
    public Degree? Degree { get; set; }
}
