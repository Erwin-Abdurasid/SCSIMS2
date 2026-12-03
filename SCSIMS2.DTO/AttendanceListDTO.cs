namespace SCSIMS2.DTO;

/// <summary>
/// DTO Model
/// </summary>
public class AttendanceListDTO
{
    public int AttendanceId { get; set; }

    public DateTime Date { get; set; }

    public required string Status { get; set; }
}
