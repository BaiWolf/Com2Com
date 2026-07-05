using System.Reflection;
using System.Windows;
using Com2Com.Services;

namespace Com2Com;

public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        LocaleManager.Initialize();
        var version = Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 0);
        var window = new MainWindow
        {
            Title = $"{Strings.AppTitle}-V{version.Major}.{version.Minor}.{version.Build}"
        };
        window.Show();
    }
}
