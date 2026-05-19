using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using demo.Models;
using demo.Services;

namespace demo;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private async void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        var login = this.FindControl<TextBox>("LoginTextBox")?.Text;
        var password = this.FindControl<TextBox>("PasswordTextBox")?.Text;

        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Ошибка", 
                "Введите логин и пароль", 
                ButtonEnum.Ok);
            await box.ShowAsync();
            return;
        }

        var user = DatabaseHelper.Authenticate(login, password);
        
        if (user != null)
        {
            var mainWindow = new MainWindow(user);
            mainWindow.Show();
            Close();
        }
        else
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Ошибка", 
                "Неверный логин или пароль", 
                ButtonEnum.Ok);
            await box.ShowAsync();
        }
    }

    private void GuestButton_Click(object? sender, RoutedEventArgs e)
    {
        var guestUser = new User 
        { 
            Role = "Guest", 
            FullName = "Гость",
            Login = "",
            Password = ""
        };
        var mainWindow = new MainWindow(guestUser);
        mainWindow.Show();
        Close();
    }
}