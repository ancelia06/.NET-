using Contact_CodeFirst.Models;
using Contact_CodeFirst.Services;
using System;

namespace Contact_CodeFirst.Menu
{
    public class UserMenu
    {
        private readonly IUserServices _userService;

        public UserMenu(IUserServices userService)
        {
            _userService = userService;
        }

        public void Handle()
        {
            Console.WriteLine("=== User Menu ===");
            Console.WriteLine("1. Add User");
            Console.WriteLine("2. View All Users");
            Console.WriteLine("3. Back");
            Console.Write("Choose an option: ");
            var option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Console.Write("Enter Name: ");
                    var name = Console.ReadLine();
                    Console.Write("Enter Email: ");
                    var email = Console.ReadLine();

                    _userService.Add(new User { Name = name, Email = email });
                    Console.WriteLine("User added.");
                    break;

                case "2":
                    var users = _userService.GetAllUsers();
                    foreach (var user in users)
                        Console.WriteLine($"{user.UserId}: {user.Name} | {user.Email}");
                    break;

                case "3":
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}
