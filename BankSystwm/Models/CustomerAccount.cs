using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Models
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }
        public int AccountId { get; set; }

        public string OwnershipType { get; set; } = null!;
        public DateTime OwnershipStartDate { get; set; }
        public string AccountStatus { get; set; } = null!;

        // Navigation
        public Customer Customer { get; set; } = null!;
        public Account Account { get; set; } = null!;
    }
}
