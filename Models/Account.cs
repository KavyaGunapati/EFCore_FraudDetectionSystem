using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        [Required, MaxLength(12)]
        public int AccountNumber { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "Balance should be more than 0")]
        public decimal Balance { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ICollection<Transaction> Transactions = new List<Transaction>();
        public int BankId { get; set; }
        public Bank Bank { get; set; } = null!;
    }
}
