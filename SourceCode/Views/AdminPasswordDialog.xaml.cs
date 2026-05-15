using System.Windows;
using System.Windows.Input;

namespace AutoPartsApp.Views;

public partial class AdminPasswordDialog : Window
{
    public string EnteredPassword { get; private set; } = string.Empty;

    public AdminPasswordDialog()
    {
        InitializeComponent();
        Loaded += (_, _) => PwdBox.Focus();
    }

    private void Ok_Click(object sender, RoutedEventArgs e) => Confirm();
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void PwdBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) Confirm();
        if (e.Key == Key.Escape) { DialogResult = false; Close(); }
    }

    private void Confirm()
    {
        EnteredPassword = PwdBox.Password;
        DialogResult = true;
        Close();
    }
}
