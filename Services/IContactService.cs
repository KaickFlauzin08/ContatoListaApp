using ContactListApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactListApp.Services
{
    public interface IContactService
    {
        Task <List<ContactItem>> GetAllContacts();

        Task AddContact(ContactItem task);
        Task DeleteContact(ContactItem task);
    }
}
