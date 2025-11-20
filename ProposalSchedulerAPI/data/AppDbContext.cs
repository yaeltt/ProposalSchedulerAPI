using Microsoft.EntityFrameworkCore;
using ProposalSchedulerAPI.BL;
using ProposalSchedulerAPI.Models;

namespace ProposalSchedulerAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Package> Packages { get; set; }
    public DbSet<Proposal> Proposals { get; set; }
    public DbSet<propsalNoImages> GetAllPropsals { get; set; }
}
