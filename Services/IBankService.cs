using Software_Layered_Archituctre_example.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Software_Layered_Archituctre_example.Services
{
    public interface IBankService
    {
        void CreateAccount(string name, decimal initialBalance);
        void Deposit(int id, decimal amount);
        void Withdraw(int id, decimal amount);
        BankAccount GetAccount(int id);
        List<BankAccount> GetAllAccounts();
    }
}
