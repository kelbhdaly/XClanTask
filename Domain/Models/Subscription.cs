using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Subscription
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public int PlanId { get; set; }
        public Plan? Plan { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public Payment Payment { get; set; }
    }
}
