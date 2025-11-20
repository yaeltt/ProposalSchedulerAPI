using ProposalSchedulerAPI.Models;

namespace ProposalSchedulerAPI.Contracts
{
    public interface IProposalService
    {
        public List<PropsalsModel> GetAllPropsals();
        public List<string> getImagesById(int id);
        public PropsalsModel GetPropById(int id);
    }
}
