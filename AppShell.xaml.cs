namespace ContactListApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("AddContactPage", typeof(Views.AddContactPage));
        }
    }
}
