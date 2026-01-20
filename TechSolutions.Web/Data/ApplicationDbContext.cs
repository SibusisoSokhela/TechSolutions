using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TechSolutions.Web.Data;
using TechSolutions.Web.Models;

namespace TechSolutions.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
    }
}
