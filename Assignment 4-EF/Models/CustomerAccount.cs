using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4_EF.Models
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int AccountId { get; set; }
        public Account Account { get; set; }

        public DateTime OwnershipStartDate { get; set; }
        public string OwnershipType { get; set; }  
        public string Status { get; set; }         
    }
}
