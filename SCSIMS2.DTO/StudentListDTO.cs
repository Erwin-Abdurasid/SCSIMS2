namespace SCSIMS2.DTO;

/// <summary>
/// DTO Model
/// </summary>
public class StudentListDTO
{
    public int StudentId { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public bool Gender { get; set; }

    public required string Address { get; set; }
}
