using Contact_CodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contact_CodeFirst.Repository
{
    public interface IContactRepository
    {
        Contact GetById(int id);
        List<Contact> GetAllActiveByUserId(int userId);
        void Add(Contact contact);
        void Update(Contact contact);
        void Delete(int id);
        IEnumerable<Contact> GetAll();

    }


}
