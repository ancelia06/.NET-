using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contact_CodeFirst.Models
{
    public enum UserRole
    {
        Admin,
        Staff
    }
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsActive { get; set; }

        public List<Contact> Contacts { get; set; }
        public UserRole Role { get; set; }


    }
}
