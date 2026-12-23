using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace NovaDock;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        Loaded += (_, _) =>
        {
            Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
            Top = SystemParameters.PrimaryScreenHeight - Height - 42;
        };

        MouseLeftButtonDown += (_, e) =>
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        };
    }

    private static void Run(string file, string? args = null)
    {
        try
        {
            Process.Start(new ProcessStartInfo(file, args ?? "")
            {
                UseShellExecute = true
            });
        }
        catch
        {
            MessageBox.Show("No se pudo abrir: " + file, "NovaDock");
        }
    }

    private void Explorer_Click(object sender, RoutedEventArgs e) => Run("explorer.exe");
    private void Edge_Click(object sender, RoutedEventArgs e) => Run("msedge.exe");
    private void Code_Click(object sender, RoutedEventArgs e) => Run("code");
    private void Terminal_Click(object sender, RoutedEventArgs e) => Run("wt.exe");
    private void Settings_Click(object sender, RoutedEventArgs e) => Run("ms-settings:");
    private void Recycle_Click(object sender, RoutedEventArgs e) => Run("explorer.exe", "shell:RecycleBinFolder");
    private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
}
