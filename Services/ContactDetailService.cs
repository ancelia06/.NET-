//using Contact_CodeFirst.DBContext;
using Contact_CodeFirst.Models;
using System.Collections.Generic;
using System.Linq;

namespace Contact_CodeFirst.Services
{
    public class ContactDetailService : IContactDetailService
    {
        private readonly AppDbContext _context;

        public ContactDetailService(AppDbContext context)
        {
            _context = context;
        }

        public void CreateContactDetail(ContactDetail detail)
        {
            detail.IsActive = true;
            _context.ContactDetails.Add(detail);
            _context.SaveChanges();
        }

        public void Add(ContactDetail detail)
        {
            CreateContactDetail(detail); 
        }

        public IEnumerable<ContactDetail> GetAllContactDetails()
        {
            return _context.ContactDetails.Where(cd => cd.IsActive).ToList();
        }

        public List<ContactDetail> GetByContact(int contactId)
        {
            return _context.ContactDetails
                           .Where(cd => cd.ContactId == contactId && cd.IsActive)
                           .ToList();
        }

        public ContactDetail GetById(int id)
        {
            var detail = _context.ContactDetails.Find(id);
            return (detail != null && detail.IsActive) ? detail : null;
        }

        public void Update(ContactDetail detail)
        {
            var existing = _context.ContactDetails.Find(detail.ContactDetailId);
            if (existing != null)
            {
                existing.PhoneNumber = detail.PhoneNumber;
                existing.Email = detail.Email;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var detail = _context.ContactDetails.Find(id);
            if (detail != null)
            {
                detail.IsActive = false;
                _context.SaveChanges();
            }
        }
    }
}
