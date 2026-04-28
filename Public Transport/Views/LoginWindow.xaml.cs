using System;
using System.Windows;
using PublicTransport.Models;

namespace PublicTransport.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // МЕТОД ЗА ВХОД
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var user = AppSession.Auth.Login(txtLoginUser.Text, txtLoginPass.Password);

            if (user != null)
            {
                AppSession.CurrentUser = user;
                DialogResult = true; 
            }
            else
            {
                MessageBox.Show("Грешно име или парола!", "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // МЕТОД ЗА РЕГИСТРАЦИЯ
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string user = txtRegUser.Text;
                string pass = txtRegPass.Password;

                UserRole selectedRole = cmbRole.SelectedIndex == 1 ? UserRole.Admin : UserRole.Passenger;

                if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
                {
                    MessageBox.Show("Моля, попълнете всички полета.");
                    return;
                }

                // Викаме базата данни
                AppSession.Auth.Register(user, pass, selectedRole);

                MessageBox.Show("Успешна регистрация! Сега можете да влезете от таб 'Вход'.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Изчистваме полетата
                txtRegUser.Text = "";
                txtRegPass.Password = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Грешка при регистрация", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}