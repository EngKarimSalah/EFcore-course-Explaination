using Software_Layered_Archituctre_example.Models;

namespace Software_Layered_Archituctre_example.Services
{
    internal interface IBankingService
    {
        void CreateAccount(string holder, decimal amount);
        void Deposit(int id, decimal amount);
        IEnumerable<BankAccount> GetAllAccounts();
    }
}