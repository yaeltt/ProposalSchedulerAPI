namespace ProposalSchedulerAPI.Models
{
    public class invitationModel
    {
        public int customerId { get; set; }
        public string date { get; set; }
        public string time { get; set; }
        public string place { get; set; }
        public string note { get; set; }
        public int proposalId { get; set; }
    }
}
