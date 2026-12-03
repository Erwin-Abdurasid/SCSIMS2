namespace SCSIMS2.DTO;

/// <summary>
/// DTO Model
/// </summary>
public class FeeListDTO
{
    public int FeeId { get; set; }

    public required string Reason { get; set; }

    public decimal AmountDue { get; set; }

    public DateTime DueDate { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }
}
