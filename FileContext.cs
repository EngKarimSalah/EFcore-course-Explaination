using Software_Layered_Archituctre_example.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Software_Layered_Archituctre_example
{
    public static class FileContext
    {
        private static string filePath = "accounts.json";

        public static List<BankAccount> LoadAccounts()
        {
            if (!File.Exists(filePath))
                return new List<BankAccount>();

            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<BankAccount>>(json) ?? new List<BankAccount>();
        }

        public static void SaveAccounts(List<BankAccount> accounts)
        {
            var json = JsonSerializer.Serialize(accounts);
            File.WriteAllText(filePath, json);
        }
    }
}
