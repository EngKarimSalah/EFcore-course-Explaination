using Software_Layered_Archituctre_example.Models;

namespace Software_Layered_Archituctre_example.Repositories
{
    public interface IBankAccountRepository
    {
        void AddAccount(BankAccount account);
        BankAccount GetAccount(int id);
        List<BankAccount> GetAllAccounts();
        void UpdateAccount(BankAccount account);
    }
}