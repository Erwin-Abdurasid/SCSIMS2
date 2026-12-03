namespace SCSIMS2.DTO;

/// <summary>
/// DTO Model
/// </summary>
public class FeeDTO
{
    public int FeeId { get; set; }

    public int StudentId { get; set; }

    public decimal AmountDue { get; set; }

    public decimal AmountPaid { get; set; }

    public DateTime DueDate { get; set; }

    public required string Status { get; set; }

    // Navigation
    public StudentDTO? Student { get; set; }
}
