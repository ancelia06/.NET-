using Contact_CodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contact_CodeFirst.Services
{
    public interface IContactDetailService
    {
        ContactDetail GetById(int id);
        List<ContactDetail> GetByContact(int contactId);
        void Add(ContactDetail detail);
        void Update(ContactDetail detail);
        void Delete(int id);
        void CreateContactDetail(ContactDetail detail);
        IEnumerable<ContactDetail> GetAllContactDetails();

      
    }


}
