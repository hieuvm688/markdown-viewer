using System.Windows;

namespace MarkdownViewer.Wpf;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var mainWindow = new MainWindow();
        mainWindow.Show();

        if (e.Args.Length > 0)
        {
            mainWindow.OpenMarkdownFile(e.Args[0]);
        }
    }
}
