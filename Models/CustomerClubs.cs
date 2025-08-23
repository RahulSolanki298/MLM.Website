using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class CustomerClubs
    {
        public int Id { get; set; }

        public string CustomerId { get; set; }
        
        public string CustomerName { get; set; }

        public int ClubId { get; set; }

        public DateTime? RegisterDate { get; set; }

        public bool IsActive { get; set; }
    }
}
