using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4_EF.Models
{
    public class Branch
    {
        public int BranchId { get; set; }
        public string BranchCode { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }

        public int ManagerId { get; set; }
        public Manager Manager { get; set; }

        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}
