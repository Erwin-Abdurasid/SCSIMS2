namespace SCSIMS2.API.Models;

/// <summary>
/// API Model
/// </summary>
public class Fee
{
    [Key]
    public int FeeId { get; set; }

    public int StudentId { get; set; }

    [Required]
    public required string Reason { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Amount Due must be a positive value.")]
    public decimal AmountDue { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Amount Paid must be a positive value.")]
    public decimal AmountPaid { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime DueDate { get; set; }

    [Required]
    public required string Status { get; set; }

    // Navigation
    public Student? Student { get; set; }
}
