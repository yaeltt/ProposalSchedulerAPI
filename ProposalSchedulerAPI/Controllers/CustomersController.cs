using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProposalSchedulerAPI.Contracts;
using ProposalSchedulerAPI.Data;
using ProposalSchedulerAPI.Models;

namespace ProposalSchedulerAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    ICustomerService customerService;
    public CustomersController(ICustomerService customerS)
    {
        customerService = customerS;
    }
    [HttpGet("GetAllCustomers")]
    public IActionResult GetCustomers()
    {
        return Ok(customerService.GetAllCustomers());
    }

    [HttpPut("AddUser")]
    public IActionResult addUser(Customer customer)
    {
        int customerId = customerService.addUser(customer);
        return Ok(customerId);
    }
    [HttpGet("GetUserByEmailAndPassword")]
    public IActionResult GetUserByEmailAndPassword(string email, string pass)
    {
        return Ok(customerService.GetUserByEmailAndPassword(email, pass));
    }
    [HttpGet("getCustomerNameById")]
    public IActionResult getCustomerNameById(int id)
    {
        return Ok(customerService.getCustomerNameById(id));
    }

}
