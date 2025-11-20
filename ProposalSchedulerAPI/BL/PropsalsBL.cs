using ProposalSchedulerAPI.Contracts;
using ProposalSchedulerAPI.DAL;
using ProposalSchedulerAPI.Models;

namespace ProposalSchedulerAPI.BL
{
    public class PropsalsBL : IProposalService
    {

        PropsalsDAL PropsalsDataBaseManager;
        public PropsalsBL(PropsalsDAL Propsals)
        {
            PropsalsDataBaseManager = Propsals;
        }

        public List<PropsalsModel> GetAllPropsals()

        {
            return PropsalsDataBaseManager.GetAllPropsals();
        }

        public List<string> getImagesById(int id)
        {
            return PropsalsDataBaseManager.getImagesById(id);
        }

        public PropsalsModel GetPropById(int id)
        {
            return PropsalsDataBaseManager.GetPropById(id);
        }
    }
}
