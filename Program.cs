using Software_Layered_Archituctre_example.Models;
using Software_Layered_Archituctre_example.Repositories;
using Software_Layered_Archituctre_example.Services;


namespace Software_Layered_Archituctre_example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            using BankDbContext context = new BankDbContext();
            context.Database.EnsureCreated();

            IBankingRepo bankingRepo = new BankingRepo(context);
            IBankingService bankingService = new BankingService(bankingRepo);


            bankingService.CreateAccount("nada", 1000);
            bankingService.CreateAccount("ahmed", 1500);

            foreach (var acc in bankingService.GetAllAccounts())
            {
                Console.WriteLine($"{acc.Id} - {acc.HolderName} - {acc.Balance}");
            }

            bankingService.Deposit(1, 500);
            Console.WriteLine("\nAfter deposit:");
            foreach (var acc in bankingService.GetAllAccounts())
            {
                Console.WriteLine($"{acc.Id} - {acc.HolderName} - {acc.BalanceAmount}");
            }


          ////////////////////  Working with File system

            //IBankAccountRepository repo = new BankAccountRepository();
            //IBankService bankService = new BankService(repo);

            //while (true)
            //{
            //    Console.WriteLine("1. Create Account");
            //    Console.WriteLine("2. Deposit");
            //    Console.WriteLine("3. Withdraw");
            //    Console.WriteLine("4. Show Account");
            //    Console.WriteLine("5. Exit");
            //    Console.Write("Choose option: ");
            //    var choice = Console.ReadLine();

            //    switch (choice)
            //    {
            //        case "1":
            //            Console.Write("Name: ");
            //            var name = Console.ReadLine();
            //            Console.Write("Initial Balance: ");
            //            var balance = decimal.Parse(Console.ReadLine());
            //            bankService.CreateAccount(name, balance);
            //            Console.WriteLine("Account created.\n");
            //            break;

            //        case "2":
            //            Console.Write("Account ID: ");
            //            int idD = int.Parse(Console.ReadLine());
            //            Console.Write("Amount: ");
            //            decimal amountD = decimal.Parse(Console.ReadLine());
            //            bankService.Deposit(idD, amountD);
            //            Console.WriteLine("Deposit done.\n");
            //            break;

            //        case "3":
            //            Console.Write("Account ID: ");
            //            int idW = int.Parse(Console.ReadLine());
            //            Console.Write("Amount: ");
            //            decimal amountW = decimal.Parse(Console.ReadLine());
            //            bankService.Withdraw(idW, amountW);
            //            Console.WriteLine("Withdraw done.\n");
            //            break;

            //        case "4":
            //            Console.Write("Account ID: ");
            //            int idS = int.Parse(Console.ReadLine());
            //            var acc = bankService.GetAccount(idS);
            //            if (acc != null)
            //                Console.WriteLine($"ID: {acc.Id}, Name: {acc.HolderName}, Balance: {acc.Balance}");
            //            else
            //                Console.WriteLine("Account not found.");
            //            Console.WriteLine();
            //            break;

            //        case "5":
            //            return;

            //        default:
            //            Console.WriteLine("Invalid option.\n");
            //            break;
            //    }
            //}
        }
    }
}
