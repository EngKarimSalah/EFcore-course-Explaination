using Software_Layered_Archituctre_example.Models;

namespace Software_Layered_Archituctre_example.Repositories
{
    public interface IBankingRepo
    {
        void Add(BankAccount account);
        void Delete(int id);
        List<BankAccount> GetAll();
        BankAccount GetById(int id);
        void Update(BankAccount account);
    }
}