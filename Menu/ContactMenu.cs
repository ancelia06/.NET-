using Contact_CodeFirst.Models;
using Contact_CodeFirst.Services;
using System;

namespace Contact_CodeFirst.Menu
{
    public class ContactMenu
    {
        private readonly IContactService _contactService;

        public ContactMenu(IContactService contactService)
        {
            _contactService = contactService;
        }

        public void Handle()
        {
            Console.WriteLine("=== Contact Menu ===");
            Console.WriteLine("1. Add Contact");
            Console.WriteLine("2. View All Contacts");
            Console.WriteLine("3. Back");
            Console.Write("Choose an option: ");
            var option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Console.Write("Enter User ID: ");
                    int userId = int.Parse(Console.ReadLine());
                    Console.Write("Enter Contact Name: ");
                    string contactName = Console.ReadLine();

                    _contactService.CreateContact(new Contact { UserId = userId, ContactName = contactName });
                    Console.WriteLine("Contact added.");
                    break;

                case "2":
                    var contacts = _contactService.GetAllContacts();
                    if (contacts.Any())
                    {
                        foreach (var contact in contacts)
                        {
                            Console.WriteLine($"ContactId: {contact.ContactId}, Name: {contact.ContactName}, UserId: {contact.UserId}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No contacts found.");
                    }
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
