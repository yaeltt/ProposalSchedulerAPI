using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProposalSchedulerAPI.Models;
using System.Data;
using System.Diagnostics.Metrics;
using System.Numerics;

namespace ProposalSchedulerAPI.DAL
{
    public class CustomersDAL
    {
        BaseDataBaseManager dataBaseManager;

        public CustomersDAL(BaseDataBaseManager dbNanager)
        {
                dataBaseManager = dbNanager;
        }

        public List<Customer> GetAllCustomers()
        {
            try
            {
                return dataBaseManager.GetListFromSQL<Customer>("GetAllCustomers", CommandType.StoredProcedure);    
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public int addUser(Customer customer)
        {
            try
            {
                return dataBaseManager.UpdateAndInsertToTable("AddUser", CommandType.StoredProcedure,
                    BaseDataBaseManager.CreateParameter("@firstName", customer.firstName),
                    BaseDataBaseManager.CreateParameter("@lastName", customer.lastName),
                    BaseDataBaseManager.CreateParameter("@email", customer.email),
                    BaseDataBaseManager.CreateParameter("@phone", customer.phone),
                    BaseDataBaseManager.CreateParameter("@userPassword", customer.userPassword)
                    );
               
            }
            catch (Exception e)
            {
                throw e;

            }
            
        }
        public Customer GetUserByEmailAndPassword(string email, string password)
        {
            try
            {
              

                DataTable dt = dataBaseManager.GetDataTable("GetUserByEmailAndPassword", CommandType.StoredProcedure,
                      BaseDataBaseManager.CreateParameter("@email", email),
                    BaseDataBaseManager.CreateParameter("@userPassword", password));

                if (dt.Rows.Count == 0)
                    return null;

                var row = dt.Rows[0];

                return new Customer
                {
                    CustomerId = (int)row["customerId"],
                    firstName = row["firstName"].ToString(),
                    lastName = row["lastName"].ToString(),
                    email = row["email"].ToString(),
                    phone = row["phone"].ToString(),
                    userPassword = row["userPassword"].ToString()
                };
            
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public string getCustomerNameById(int id)
        {
            try
            {


                DataTable dt = dataBaseManager.GetDataTable("getCustomerNameById", CommandType.StoredProcedure,
                      BaseDataBaseManager.CreateParameter("@customerId", id));

                if (dt.Rows.Count == 0)
                    return null;

                var row = dt.Rows[0];

                return dt.ToString();

            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
