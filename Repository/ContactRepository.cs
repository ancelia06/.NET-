//using Contact_CodeFirst.DBContext;
using Contact_CodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contact_CodeFirst.Repository;
using Microsoft.EntityFrameworkCore;


namespace Contact_CodeFirst.Repository
{
    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _context;
        public ContactRepository(AppDbContext context) => _context = context;

        public void Add(Contact contact)
        {
            _context.Contacts.Add(contact);
            _context.SaveChanges(); 
        }

        public void Update(Contact contact) => _context.Contacts.Update(contact);
        public void Delete(int id)
        {
            var contact = GetById(id);
            if (contact != null) { contact.IsActive = false; _context.SaveChanges(); }
        }

        public Contact GetById(int id) => _context.Contacts.FirstOrDefault(c => c.ContactId == id);
        public List<Contact> GetAllActiveByUserId(int userId)
            => _context.Contacts.Where(c => c.UserId == userId && c.IsActive).ToList();

        public IEnumerable<Contact> GetAll()
        {
            return _context.Contacts.ToList();
        }

    }

}


