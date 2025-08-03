using Contact_CodeFirst.Models;
using Contact_CodeFirst.Repository;
using System.Collections.Generic;
using System.Linq;

namespace Contact_CodeFirst.Services
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _contactRepository;

        public ContactService(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public void CreateContact(Contact contact)
        {
            contact.IsActive = true;
            _contactRepository.Add(contact);
        }

        public void Add(Contact contact) => CreateContact(contact);

        public IEnumerable<Contact> GetAllContacts()
        {
            return _contactRepository.GetAll().Where(c => c.IsActive);
        }

        public Contact GetById(int id)
        {
            var contact = _contactRepository.GetById(id);
            return contact != null && contact.IsActive ? contact : null;
        }

        public void Update(Contact updatedContact)
        {
            var existing = _contactRepository.GetById(updatedContact.ContactId);
            if (existing != null)
            {
                existing.ContactName = updatedContact.ContactName;
                existing.UserId = updatedContact.UserId;
                _contactRepository.Update(existing);
            }
        }

        public void Delete(int id)
        {
            var contact = _contactRepository.GetById(id);
            if (contact != null)
            {
                contact.IsActive = false;
                _contactRepository.Update(contact);
            }
        }

        public List<Contact> GetByUser(int userId)
        {
            return _contactRepository.GetAllActiveByUserId(userId);
        }
    }
}
