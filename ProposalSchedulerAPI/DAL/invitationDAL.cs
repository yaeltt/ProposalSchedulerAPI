using ProposalSchedulerAPI.Models;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProposalSchedulerAPI.DAL
{
  
    public class invitationDAL
    {
        BaseDataBaseManager dataBaseManager;
            public invitationDAL(BaseDataBaseManager dbNanager)
        {
            dataBaseManager = dbNanager;
        }
        public int CreateNewInvitation(invitationModel invitation)
        {
            try
            {
                return dataBaseManager.UpdateAndInsertToTable("CreateNewInvitation", CommandType.StoredProcedure,
                    BaseDataBaseManager.CreateParameter("@customerId", invitation.customerId),
                    BaseDataBaseManager.CreateParameter("@date", invitation.date),
                    BaseDataBaseManager.CreateParameter("@time", invitation.time),
                    BaseDataBaseManager.CreateParameter("@place", invitation.place),
                    BaseDataBaseManager.CreateParameter("@note", invitation.note),
                    BaseDataBaseManager.CreateParameter("@proposalId", invitation.proposalId)
                    );

            }
            catch (Exception e)
            {
                throw e;

            }

        }
        public List<invitationModel> GetAllInvitations()
        {
            try
            {
                return dataBaseManager.GetListFromSQL<invitationModel>("GetAllInvitations", CommandType.StoredProcedure);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

    }
}
