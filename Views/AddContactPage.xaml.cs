using ContactListApp.ViewModels;

namespace ContactListApp.Views;

public partial class AddContactPage : ContentPage
{
    public AddContactPage(AddContactViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}
