//using Contact_CodeFirst.DBContext;
using Contact_CodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contact_CodeFirst.Repository
{
    public class ContactDetailRepository : IContactDetailRepository
    {
        private readonly AppDbContext _context;
        public ContactDetailRepository(AppDbContext context) => _context = context;

        public void Add(ContactDetail detail) => _context.ContactDetails.Add(detail);
        public void Update(ContactDetail detail) => _context.ContactDetails.Update(detail);
        public void SoftDelete(int id)
        {
            var detail = GetById(id);
            if (detail != null) { detail.IsActive = false; _context.SaveChanges(); }
        }

        public ContactDetail GetById(int id) => _context.ContactDetails.FirstOrDefault(cd => cd.ContactDetailId == id);
        public List<ContactDetail> GetAllActiveByContactId(int contactId)
            => _context.ContactDetails.Where(cd => cd.ContactId == contactId && cd.IsActive).ToList();
    }


}
