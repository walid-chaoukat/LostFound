using System.ComponentModel.DataAnnotations;

namespace WALID_DEVBOX.Models;

public class Claim
{
    public int Id { get; set; }

    public string ClaimantName { get; set; } = string.Empty;

    public string ClaimantEmail { get; set; } = string.Empty;

    public string ClaimantPhone { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";

    public string Notes { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime ClaimDate { get; set; } = DateTime.Today;

    public int ItemId { get; set; }

    public Item? Item { get; set; }
}
