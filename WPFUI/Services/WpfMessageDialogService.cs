using System.Windows;
public class WpfMessageDialogService : IMessageDialogService
{
    public void ShowSuccessDialog(string message, string title)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
    }
}