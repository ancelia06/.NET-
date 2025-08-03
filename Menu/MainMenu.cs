using Contact_CodeFirst.Services;
using Microsoft.Extensions.DependencyInjection;
using Contact_CodeFirst.Models;

namespace Contact_CodeFirst.Menu
{
    public class MainMenu
    {
        private readonly UserMenu _userMenu;
        private readonly ContactMenu _contactMenu;
        private readonly ContactDetailMenu _contactDetailMenu;
        private readonly User _currentUser;

        public MainMenu(IServiceProvider provider, User currentUser)
        {
            _userMenu = new UserMenu(provider.GetService<IUserServices>());
            _contactMenu = new ContactMenu(provider.GetService<IContactService>());
            _contactDetailMenu = new ContactDetailMenu(provider.GetService<IContactDetailService>());
            _currentUser = currentUser;
        }

        public void Display()
        {
            string option;
            do
            {
                Console.Clear();
                Console.WriteLine("==== Contact Management System ====");
                Console.WriteLine($"Logged in as: {_currentUser.Name} ({_currentUser.Role})\n");

                if (_currentUser.Role == UserRole.Admin)
                {
                    Console.WriteLine("1. Manage Users");
                    Console.WriteLine("2. Exit");
                }
                else if (_currentUser.Role == UserRole.Staff)
                {
                    Console.WriteLine("1. Manage Contacts");
                    Console.WriteLine("2. Manage Contact Details");
                    Console.WriteLine("3. Exit");
                }

                Console.Write("\nSelect an option: ");
                option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        if (_currentUser.Role == UserRole.Admin)
                            _userMenu.Handle();
                        else if (_currentUser.Role == UserRole.Staff)
                            _contactMenu.Handle();
                        else
                            Console.WriteLine("Access Denied.");
                        break;

                    case "2":
                        if (_currentUser.Role == UserRole.Admin)
                            Console.WriteLine("Exiting... Goodbye!");
                        else if (_currentUser.Role == UserRole.Staff)
                            _contactDetailMenu.Handle();
                        else
                            Console.WriteLine("Access Denied.");
                        break;

                    case "3":
                        if (_currentUser.Role == UserRole.Staff)
                            Console.WriteLine("Exiting... Goodbye!");
                        else
                            Console.WriteLine("Invalid option.");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }

            } while ((_currentUser.Role == UserRole.Admin && option != "2") ||
                     (_currentUser.Role == UserRole.Staff && option != "3"));
        }
    }
}
