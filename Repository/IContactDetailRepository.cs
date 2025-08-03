using Contact_CodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contact_CodeFirst.Repository
{
    public interface IContactDetailRepository
    {
        ContactDetail GetById(int id);
        List<ContactDetail> GetAllActiveByContactId(int contactId);
        void Add(ContactDetail detail);
        void Update(ContactDetail detail);
        void SoftDelete(int id);
    }


}
