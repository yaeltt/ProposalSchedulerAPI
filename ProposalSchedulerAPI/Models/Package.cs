namespace ProposalSchedulerAPI.Models;

public class Package
{
    public int PackageId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }

   // public List<Proposal> Proposals { get; set; }
}
