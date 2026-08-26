using ContactListApp.ViewModels;

namespace ContactListApp.Views;
public partial class ContactPage : ContentPage
{
    private readonly ContactsViewModel _viewModel;

    public ContactPage(ContactsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadContactsAsync();
    }
}