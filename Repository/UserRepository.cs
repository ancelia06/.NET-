//using Contact_CodeFirst.DbContext;
using Contact_CodeFirst.Models;
using Contact_CodeFirst.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Contact_CodeFirst.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) => _context = context;

        public void Add(User user) => _context.Users.Add(user);
        public void Update(User user) => _context.Users.Update(user);
        public void SoftDelete(int id)
        {
            var user = GetById(id);
            if (user != null) { user.IsActive = false; _context.SaveChanges(); }
        }

        public User GetById(int id) => _context.Users.FirstOrDefault(u => u.UserId == id);
        public List<User> GetAllActive() => _context.Users.Where(u => u.IsActive).ToList();
    }


}
