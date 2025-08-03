using Contact_CodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Contact_CodeFirst.Services
{
 
    
        public interface IUserServices
        {
            User GetById(int id);
            List<User> GetAllUsers();
            void Add(User user);
            void Update(User user);
            void Delete(int id);
        }

    }
