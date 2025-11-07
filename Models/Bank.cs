using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    public class Bank
    {
        public int BankId { get; set; }
        public String BankName { get; set; } = null!;
        public String Location { get; set; } = null!;

        public ICollection<Account> Accounts = new List<Account>();
    }
}
