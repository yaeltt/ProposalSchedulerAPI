namespace ProposalSchedulerAPI.Models;

public class Proposal
{
    public int ProposalId { get; set; }
    public int CustomerId { get; set; }
    public int PackageId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public string Location { get; set; }
    public string Status { get; set; } = "Scheduled";
    public string Notes { get; set; }

    public Customer Customer { get; set; }
    public Package Package { get; set; }
}
