using Contact_CodeFirst.Menu;
using Contact_CodeFirst.Models;
using Contact_CodeFirst.Services;

namespace Contact_CodeFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var provider = DIContainer.ConfigureServices();

            Console.WriteLine("==== Contact Management System ====");
            Console.WriteLine("Login as:");
            Console.WriteLine("1. Admin");
            Console.WriteLine("2. Staff");
            Console.Write("Enter your choice (1 or 2): ");

            var input = Console.ReadLine();
            UserRole selectedRole;

            switch (input)
            {
                case "1":
                    selectedRole = UserRole.Admin;
                    break;
                case "2":
                    selectedRole = UserRole.Staff;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Defaulting to Staff.");
                    selectedRole = UserRole.Staff;
                    break;
            }

            
            var currentUser = new User
            {
                UserId = 1,
                Name = "Demo User",
                Email = "demo@example.com",
                Role = selectedRole
            };

            var mainMenu = new MainMenu(provider, currentUser);
            mainMenu.Display();
        }
    }
}
