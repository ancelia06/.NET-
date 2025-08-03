using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contact_CodeFirst.Models
{
    public class ContactDetail
    {
        public int ContactDetailId { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public int ContactId { get; set; }
        public Contact Contact { get; set; }
        public bool IsActive { get; set; } = true;

    }

}
