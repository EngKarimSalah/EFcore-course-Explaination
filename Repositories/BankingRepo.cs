using Software_Layered_Archituctre_example.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Software_Layered_Archituctre_example.Repositories
{
    public class BankingRepo : IBankingRepo
    {

        private readonly BankDbContext _context;

        public BankingRepo(BankDbContext context)
        {
            _context = context;
        }

        public void Add(BankAccount account)
        {
            _context.BankAccounts.Add(account);
            _context.SaveChanges();
        }

        public List<BankAccount> GetAll()
        {
            return _context.BankAccounts.ToList();
        }

        public BankAccount GetById(int id)
        {
            return _context.BankAccounts.Find(id);
        }

        public void Update(BankAccount account)
        {
            _context.BankAccounts.Update(account);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var acc = GetById(id);
            if (acc != null)
            {
                _context.BankAccounts.Remove(acc);
                _context.SaveChanges();
            }
        }




    }
}
