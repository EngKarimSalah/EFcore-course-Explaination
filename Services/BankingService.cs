using Software_Layered_Archituctre_example.Models;
using Software_Layered_Archituctre_example.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Software_Layered_Archituctre_example.Services
{
    internal class BankingService : IBankingService
    {
        private readonly IBankingRepo _repository;

        public BankingService(IBankingRepo repository)
        {
            _repository = repository;
        }

        public void CreateAccount(string holder, decimal amount)
        {
            var acc = new BankAccount
            {
                HolderName = holder,
                BalanceAmount = amount
            };

            _repository.Add(acc);
        }

        public IEnumerable<BankAccount> GetAllAccounts()
        {
            return _repository.GetAll();
        }

        public void Deposit(int id, decimal amount)
        {
            var acc = _repository.GetById(id);
            if (acc != null)
            {
                acc.BalanceAmount += amount;
                _repository.Update(acc);
            }
        }
    }
}
