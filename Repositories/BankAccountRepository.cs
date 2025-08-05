using Software_Layered_Archituctre_example.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Software_Layered_Archituctre_example.Repositories
{
    public class BankAccountRepository : IBankAccountRepository
    {

        public void AddAccount(BankAccount account)
        {
            var accounts = GetAllAccounts();
            accounts.Add(account);
            FileContext.SaveAccounts(accounts);
        }

        public BankAccount GetAccount(int id)
        {
            return GetAllAccounts().FirstOrDefault(a => a.Id == id);
        }

        public void UpdateAccount(BankAccount account)
        {
            var accounts = GetAllAccounts();
            var index = accounts.FindIndex(a => a.Id == account.Id);
            if (index != -1)
            {
                accounts[index] = account;
                FileContext.SaveAccounts(accounts);
            }
        }

        public List<BankAccount> GetAllAccounts()
        {
            return FileContext.LoadAccounts();
        }
    }
}
