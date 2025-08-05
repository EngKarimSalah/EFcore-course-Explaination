using Software_Layered_Archituctre_example.Models;
using Software_Layered_Archituctre_example.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Software_Layered_Archituctre_example.Services
{
    public class BankService : IBankService
    {
        
        
        private readonly IBankAccountRepository _repository;

        public BankService(IBankAccountRepository repository)
        {
            _repository = repository;
        }

        public void CreateAccount(string name, decimal initialBalance)
        {
            var id = _repository.GetAllAccounts().Count + 1;
            var account = new BankAccount
            {
                Id = id,
                HolderName = name,
                BalanceAmount = initialBalance
            };

            _repository.AddAccount(account);
        }

        public BankAccount GetAccount(int id)
        {
            return _repository.GetAccount(id);
        }

        public void Deposit(int id, decimal amount)
        {
            var account = _repository.GetAccount(id);
            if (account != null)
            {
                account.BalanceAmount += amount;
                _repository.UpdateAccount(account);
            }
        }

        public void Withdraw(int id, decimal amount)
        {
            var account = _repository.GetAccount(id);
            if (account != null && account.BalanceAmount >= amount)
            {
                account.BalanceAmount -= amount;
                _repository.UpdateAccount(account);
            }
        }

        public List<BankAccount> GetAllAccounts()
        {
            return _repository.GetAllAccounts();
        }
    }
}
