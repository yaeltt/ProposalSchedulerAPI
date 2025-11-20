using ProposalSchedulerAPI.DAL;
using ProposalSchedulerAPI.Models;

namespace ProposalSchedulerAPI.Contracts
{
   
    public interface ICustomerService
    {
        public List<Customer> GetAllCustomers();
        public int addUser(Customer customer);
        public Customer GetUserByEmailAndPassword(string email, string password);
        public string getCustomerNameById(int id);
    }
   

}
