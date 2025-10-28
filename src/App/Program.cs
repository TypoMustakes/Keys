using Microsoft.Extensions.DependencyInjection;
using Logic;
using Repository;

namespace Keychain;

class Program
{
    private static ServiceProvider? provider;

    static int Main()
    {
        provider = SetupServices();

        var application = Adw.Application.New("org.typomustakes.keychain", Gio.ApplicationFlags.FlagsNone);
        application.OnActivate += (sender, args) =>
        {
            var passwordStoreService = provider.GetRequiredService<IPasswordStoreService>();
            var window =  new UI.MainWindow(passwordStoreService).Window;
            window.Application = (Adw.Application)sender;
            window.Show();
        };

        return application.RunWithSynchronizationContext(null);
    }

    private static ServiceProvider SetupServices()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IPasswordStoreService, PasswordStoreService>();
        services.AddSingleton<IBookmarksRepository, BookmarksRepository>();
        services.AddSingleton<ISecretService, SecretService>();
        return services.BuildServiceProvider();
    }
}