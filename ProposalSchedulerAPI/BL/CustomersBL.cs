using ProposalSchedulerAPI.Contracts;
using ProposalSchedulerAPI.DAL;
using ProposalSchedulerAPI.Models;

namespace ProposalSchedulerAPI.BL
{
    public class CustomersBL: ICustomerService
    {
        CustomersDAL CustomerDataBaseManager;
        public CustomersBL(CustomersDAL CustomerDbManager)
        {
            CustomerDataBaseManager = CustomerDbManager;
        }

        public List<Customer> GetAllCustomers()

        {
            return CustomerDataBaseManager.GetAllCustomers();
        }
        public int addUser(Customer customer)

        {
            return CustomerDataBaseManager.addUser(customer);
        }
        public Customer GetUserByEmailAndPassword(string email, string password)
        {
            return CustomerDataBaseManager.GetUserByEmailAndPassword(email, password);
        }
        public string getCustomerNameById(int id)
        {
            return CustomerDataBaseManager.getCustomerNameById(id);
        }
    }
}
