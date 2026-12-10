using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using VigenereGui.Controllers;
using VigenereGui.Views;

namespace VigenereGui;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var vue = new MainWindow();
            _ = new VigenereController(new Vigenere(), vue);
            desktop.MainWindow = vue;
        }

        base.OnFrameworkInitializationCompleted();
    }
}