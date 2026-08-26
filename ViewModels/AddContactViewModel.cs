using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactListApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactListApp.ViewModels
{
    public partial class AddContactViewModel : ObservableObject
    {
        private readonly IContactService _contactService;

        [ObservableProperty]
        private string _nome;

        [ObservableProperty]
        private string _email;

        [ObservableProperty]
        private string _telefone;

        [ObservableProperty]
        private string _observacoes;

        [ObservableProperty]
        private string _empresa;

        public AddContactViewModel(IContactService contactService)
        {
            _contactService = contactService;
            _nome = string.Empty;
            _email = string.Empty;
            _telefone = string.Empty;
            _observacoes = string.Empty;
            _empresa = string.Empty;
        }

        [RelayCommand]
        public async Task AddContactAsync()
        {
            var contact = new Models.ContactItem
            {
                Nome = _nome,
                Email = _email,
                Telefone = _telefone,
                Observacoes = _observacoes,
                Empresa = _empresa
            };

            await _contactService.AddContact(contact);
            await Shell.Current.GoToAsync("..");
        }

    }
}
