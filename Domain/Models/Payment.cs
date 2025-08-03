using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public decimal Amount { get; set; }


        public Status Status { get; set; } // Pending, Success, Failed

        public string TransactionId { get; set; } = string.Empty;

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public int SubscriptionId { get; set; }
        public Subscription? Subscription { get; set; }
    }
}
