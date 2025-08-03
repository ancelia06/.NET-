using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contact_CodeFirst.Models
{
    public class Contact
    {
        public int ContactId { get; set; }
        public string ContactName { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
        public bool IsActive { get; set; } = true;


        public ICollection<ContactDetail> ContactDetails { get; set; }
    }

}
