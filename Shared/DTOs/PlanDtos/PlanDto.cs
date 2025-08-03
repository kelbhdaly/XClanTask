using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.PlanDto
{
    public class PlanDto
    {
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }

       
    }
}
