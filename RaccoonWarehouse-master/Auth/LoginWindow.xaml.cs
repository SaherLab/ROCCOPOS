using RaccoonWarehouse.Application.Service.AuthService;
using RaccoonWarehouse.Application.Service.Cashers;
using RaccoonWarehouse.Application.Service.Users;
using RaccoonWarehouse.Domain.Cashiers;
using RaccoonWarehouse.Domain.Cashiers.DTOs;
using RaccoonWarehouse.Domain.Enums;
using RaccoonWarehouse.Domain.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace RaccoonWarehouse.Auth
{
    public partial class LoginWindow : Window
    {
        private readonly IUserService _userService;
        private readonly ICashierSessionService _cashierSessionService;
        private readonly IUserSession _userSession;
        private readonly IAuthService _authService;
        public LoginWindow(
        IUserService userService,
        ICashierSessionService cashierSessionService,
        IUserSession userSession,
        IAuthService authService)
        {
            InitializeComponent();
            _userService = userService;
            _cashierSessionService = cashierSessionService;
            _authService = authService;
            _userSession = userSession;
        }
       

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var storyboard = new Storyboard();

            // Opacity animation
            var opacityAnim = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(300)
            };

            Storyboard.SetTarget(opacityAnim, Card);
            Storyboard.SetTargetProperty(opacityAnim, new PropertyPath(Border.OpacityProperty));
            storyboard.Children.Add(opacityAnim);

            // Scale X animation
            var scaleXAnim = new DoubleAnimation
            {
                From = 0.95,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(300)
            };

            Storyboard.SetTarget(scaleXAnim, Card);
            Storyboard.SetTargetProperty(
                scaleXAnim,
                new PropertyPath("RenderTransform.(ScaleTransform.ScaleX)")
            );
            storyboard.Children.Add(scaleXAnim);

            // Scale Y animation
            var scaleYAnim = new DoubleAnimation
            {
                From = 0.95,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(300)
            };

            Storyboard.SetTarget(scaleYAnim, Card);
            Storyboard.SetTargetProperty(
                scaleYAnim,
                new PropertyPath("RenderTransform.(ScaleTransform.ScaleY)")
            );
            storyboard.Children.Add(scaleYAnim);

            storyboard.Begin();
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Visibility = Visibility.Collapsed;


            var username = UsernameTextBox.Text.Trim();
            var password = PasswordBox.Visibility == Visibility.Visible
                ? PasswordBox.Password
                : PasswordTextBox.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter username and password");
                return;
            }

            SetLoading(true);

            try
            {
                await Task.Delay(1200);

                bool success = await _authService.AuthenticateAsync(username, password);
                if (!success)
                {
                    ShowError("Invalid username or password");
                    return;
                }

                var usersResult = await _userService
                    .GetAllWithFilteringAndIncludeAsync(u =>
                        u.Name == username || u.PhoneNumber == username);

                var user = usersResult.Data.FirstOrDefault();
                if (user == null)
                {
                    ShowError("User not found");
                    return;
                }

                var cashierSession = new CashierSessionReadDto
                {
                    Cashier = user,
                    CashierName = user.Name,
                    CashierId = user.Id,
                    Status = SessionStatus.Open,
                    StatrBalance = 0,
                    OpenedAt = DateTime.Now
                };

                _userSession.StartSession(user, cashierSession);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                // You can log this later
                MessageBox.Show(
                    $"An unexpected error occurred.\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                SetLoading(false);
            }

        }

        private void SetLoading(bool isLoading)
        {
            LoginProgress.Visibility = isLoading ? Visibility.Visible : Visibility.Collapsed;
            LoginText.Visibility = isLoading ? Visibility.Collapsed : Visibility.Visible;
            LoginButton.IsEnabled = !isLoading;
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        private void EnterToLogin(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                Login_Click(null!, null!);
        }

        private void TogglePassword(object sender, RoutedEventArgs e)
        {
            if (PasswordBox.Visibility == Visibility.Visible)
            {
                PasswordTextBox.Text = PasswordBox.Password;
                PasswordBox.Visibility = Visibility.Collapsed;
                PasswordTextBox.Visibility = Visibility.Visible;
            }
            else
            {
                PasswordBox.Password = PasswordTextBox.Text;
                PasswordTextBox.Visibility = Visibility.Collapsed;
                PasswordBox.Visibility = Visibility.Visible;
            }
        }
    }
}
