using Contact_CodeFirst.Models;
using System.Collections.Generic;

namespace Contact_CodeFirst.Services
{
    public interface IContactService
    {
        void Add(Contact contact);
        void CreateContact(Contact contact);
        IEnumerable<Contact> GetAllContacts();
        Contact GetById(int id);
        void Update(Contact contact);
        void Delete(int id);
        List<Contact> GetByUser(int userId);
    }
}
