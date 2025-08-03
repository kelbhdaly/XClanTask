using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.PaymentDtos
{
    public class PaymentDetailsDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public Status Status { get; set; } 
        public string TransactionId { get; set; } = string.Empty;
        public int SubscriptionId { get; set; }
    }
}
