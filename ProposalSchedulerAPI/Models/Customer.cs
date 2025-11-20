namespace ProposalSchedulerAPI.Models;

public class Customer
{
    public int CustomerId { get; set; }
    public string firstName { get; set; }
    public string lastName { get; set; }
    public string email { get; set; }
    public string phone { get; set; }
    public string userPassword { get; set; }


    //public List<Proposal> Proposals { get; set; }
}
