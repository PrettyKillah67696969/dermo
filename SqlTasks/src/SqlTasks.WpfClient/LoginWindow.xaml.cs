using System.Windows;

namespace SqlTasks.WpfClient;

public partial class LoginWindow : Window
{
    private readonly ApiClient _api = new(AppConfig.ApiBaseUrl);

    public LoginWindow()
    {
        InitializeComponent();
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = string.Empty;

        var username = UsernameBox.Text.Trim();
        var password = PasswordBox.Password;

        if (username.Length == 0 || password.Length == 0)
        {
            StatusText.Text = "Введите логин и пароль.";
            return;
        }

        LoginButton.IsEnabled = false;

        try
        {
            var result = await _api.LoginAsync(username, password);
            var mainWindow = new MainWindow(_api, result.Username);
            mainWindow.Show();
            Close();
        }
        catch (Exception exception)
        {
            StatusText.Text = exception.Message;
        }
        finally
        {
            LoginButton.IsEnabled = true;
        }
    }
}
