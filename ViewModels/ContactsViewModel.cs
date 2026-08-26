using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactListApp.Models;
using ContactListApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactListApp.ViewModels
{
    public partial class ContactsViewModel : ObservableObject
    {
        private readonly IContactService _contactService;

        [ObservableProperty]
        private ObservableCollection<ContactItem> _contacts;

        public ContactsViewModel(IContactService contactService)
        {
            _contactService = contactService;
            _contacts = new ObservableCollection<ContactItem>();
        }

        public async Task LoadContactsAsync()
        {
            var contacts = await _contactService.GetAllContacts();
            Contacts.Clear();
            foreach (var contact in contacts)
            {
                Contacts.Add(contact);
            }
        }

        [RelayCommand]
        public async Task AddContactAsync(ContactItem contact)
        {
            await Shell.Current.GoToAsync("AddContactPage");
        }

        [RelayCommand]
        public async Task DeleteContactAsync(ContactItem contact)
        {
            await _contactService.DeleteContact(contact);
            Contacts.Remove(contact);
        }

    }
}
