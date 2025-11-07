using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        [EmailAddress]
        public string UserEmail { get; set; } = string.Empty;
        public ICollection<Account> Accounts = new List<Account>();
    }
}
