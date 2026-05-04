using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string TransactionNumber { get; set; } = null!;
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } = null!;
        public string? Note { get; set; }

        public int AccountId { get; set; }

        // Navigation
        public Account Account { get; set; } = null!;
    }
}
