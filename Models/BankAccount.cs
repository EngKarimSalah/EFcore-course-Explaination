using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Software_Layered_Archituctre_example.Models
{
    public class BankAccount
    {
        [Key]
        public int Id { get; set; }


        [Required]
        [RegularExpression(@"^[A-Z]+[a-zA-Z\s]*$")]
        public string HolderName { get; set; }

        public decimal BalanceAmount { get; set; }

        public string address { get; set; }

    }
}
