namespace SCSIMS2.DTO;

/// <summary>
/// DTO Model
/// </summary>
public class StudentDTO
{
    public int StudentId { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public bool Gender { get; set; }

    public DateTime DOB { get; set; }

    public required string PhoneNumber { get; set; }

    public required string Email { get; set; }

    public required string Address { get; set; }

    public required string GuardianName { get; set; }

    public DateTime AdmissionDate { get; set; }

    public DateTime CurrentYear { get; set; }

    public required string DegreeName { get; set; }

    public required string DegreeAbbr { get; set; }

    public required string DegreeType { get; set; }

    public required string RequiredCredits { get; set; }

    public int Duration { get; set; }

    public required string DepartmentName { get; set; }
}
