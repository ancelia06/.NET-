using Contact_CodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contact_CodeFirst.Repository
{
    public interface IUserRepository
    {
        User GetById(int id);
        List<User> GetAllActive();
        void Add(User user);
        void Update(User user);
        void SoftDelete(int id);
    }


}
