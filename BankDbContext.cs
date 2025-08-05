using Microsoft.EntityFrameworkCore;
using Software_Layered_Archituctre_example.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Software_Layered_Archituctre_example
{
    public class BankDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(local);Initial Catalog=BankingDB;Integrated Security=True;TrustServerCertificate=True");
        }

        public DbSet<BankAccount> BankAccounts { get; set; }
    }
}
