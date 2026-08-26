using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContactListApp.Models;

namespace ContactListApp.Services
{
    public class ContactServiceSqlite : IContactService
    {
        private SQLiteAsyncConnection _dbConnection;

        private async Task ConfigDb()
        {
            if (_dbConnection != null)
            {
                return;
            }

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "contacts.db3");
            _dbConnection = new SQLiteAsyncConnection(dbPath);
            await _dbConnection.CreateTableAsync<ContactItem>();

        }
        public async Task AddContact(ContactItem task)
        {
            await ConfigDb();
            await _dbConnection.InsertAsync(task);
        }

        public async Task DeleteContact(ContactItem task)
        {
            await ConfigDb();
            await _dbConnection.DeleteAsync(task);
        }

        public async Task<List<ContactItem>> GetAllContacts()
        {
            await ConfigDb();
            return await _dbConnection.Table<ContactItem>().ToListAsync();
        }
    }
}
