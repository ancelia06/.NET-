using Contact_CodeFirst.Models;
using Contact_CodeFirst.Services;
using System;

namespace Contact_CodeFirst.Menu
{
    public class ContactDetailMenu
    {
        private readonly IContactDetailService _contactDetailService;

        public ContactDetailMenu(IContactDetailService contactDetailService)
        {
            _contactDetailService = contactDetailService;
        }

        public void Handle()
        {
            Console.WriteLine("=== Contact Detail Menu ===");
            Console.WriteLine("1. Add Contact Detail");
            Console.WriteLine("2. View All Contact Details");
            Console.WriteLine("3. Back");
            Console.Write("Choose an option: ");
            var option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Console.Write("Enter Contact ID: ");
                    int contactId = int.Parse(Console.ReadLine());
                    Console.Write("Enter Phone Number: ");
                    string phone = Console.ReadLine();
                    Console.Write("Enter Email: ");
                    string email = Console.ReadLine();

                    _contactDetailService.CreateContactDetail(new ContactDetail
                    {
                        ContactId = contactId,
                        PhoneNumber = phone,
                        Email = email
                    });
                    Console.WriteLine("Contact detail added.");
                    break;

                case "2":
                    var details = _contactDetailService.GetAllContactDetails();
                    foreach (var detail in details)
                        Console.WriteLine($"{detail.ContactDetailId}: {detail.PhoneNumber} | {detail.Email} (Contact ID: {detail.ContactId})");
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
