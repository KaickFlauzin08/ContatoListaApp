using ContactListApp.Services;
using ContactListApp.ViewModels;
using ContactListApp.Views;
using Microsoft.Extensions.Logging;

namespace ContactListApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<IContactService, ContactServiceSqlite>();
            builder.Services.AddTransient<AddContactViewModel>();
            builder.Services.AddTransient<AddContactPage>();
            builder.Services.AddTransient<ContactsViewModel>();
            builder.Services.AddTransient<ContactPage>();


            return builder.Build();
        }
    }
}
