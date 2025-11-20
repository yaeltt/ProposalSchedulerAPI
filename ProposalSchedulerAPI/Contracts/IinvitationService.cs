using ProposalSchedulerAPI.Models;

namespace ProposalSchedulerAPI.Contracts
{
    public interface IinvitationService
    {
        public int CreateNewInvitation(invitationModel invate);
     
        public List<invitationModel> GetAllInvitations();
    }
}
