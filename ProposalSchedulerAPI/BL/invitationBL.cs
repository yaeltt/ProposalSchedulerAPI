using ProposalSchedulerAPI.Contracts;
using ProposalSchedulerAPI.DAL;
using ProposalSchedulerAPI.Models;

namespace ProposalSchedulerAPI.BL
{
    public class invitationBL : IinvitationService
    {
        invitationDAL invitationDataBaseManager;
        public invitationBL(invitationDAL invitationDbManager)
        {
            invitationDataBaseManager = invitationDbManager;
        }
        public int CreateNewInvitation(invitationModel invate)
        {
            return invitationDataBaseManager.CreateNewInvitation(invate);
        }
        public List<invitationModel> GetAllInvitations()
        {
            return invitationDataBaseManager.GetAllInvitations();
        }
    }
}
