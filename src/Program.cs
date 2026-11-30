using System.Windows.Forms;

namespace GRInstaller;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        SystemTheme.AllowSystemAppMode();
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
