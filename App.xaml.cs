using Microsoft.Extensions.DependencyInjection;
using App_Xamarin.Services;

namespace App_Xamarin;

public partial class App : Application
{
    private static DatabaseService _database;

    public static DatabaseService Database
    {
        get
        {
            if (_database == null)
            {
                _database = new DatabaseService();
            }
            return _database;
        }
    }

    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}