using Autopark_DE.Model;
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
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Autopark_DE.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationWindow.xaml
    /// </summary>
    public partial class AuthorizationWindow : Window
    {
        int failedEntryCount = 0;
        public AuthorizationWindow()
        {
            InitializeComponent();
        }
        private void LoginBtn_Click_1(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginTb.Text) ||
                string.IsNullOrEmpty(PasswordPb.Password))
            {
                MessageBox.Show("Заполните все поля!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else
            {
                App.CurrentUser = App.context.SistemUser.FirstOrDefault(systemUser => systemUser.Login == LoginTb.Text && systemUser.Password == PasswordPb.Password);

                if (App.CurrentUser != null)
                {
                    if (App.CurrentUser.IsBlocked == false)
                    {
                        CaptchaWindow captchaWindow = new CaptchaWindow();
                        if (captchaWindow.ShowDialog() == true)
                        {
                            // Авторизация
                            if (App.CurrentUser.role_id == 1)
                            {
                                AdministratorWindow administratorWindow = new AdministratorWindow();
                                administratorWindow.Show();
                            }
                            else
                            {
                                UserWindow userWindow = new UserWindow();
                                userWindow.Show();
                            }

                            Close();
                        }
                        else
                        {
                            // Подсчёт кол-ва неудачных попыток из-за неправильно введённой капчи
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Учётная запись заблокирована!.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    // Блокировка
                    string login = App.context.SistemUser.FirstOrDefault(systemUser => systemUser.Login == LoginTb.Text).Login;

                    if (string.IsNullOrEmpty(login))
                    {
                        MessageBox.Show($"Введён неправильный логин и пароль.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else
                    {
                        // Подсчёт кол-ва неудачных попыток
                        failedEntryCount++;
                        MessageBox.Show($"Введён неверный пароль. Осталось попыток: {failedEntryCount} из 3", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);

                        if (failedEntryCount == 3)
                        {
                            MessageBox.Show("Пользователь заблокирован!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                            failedEntryCount = 0;
                            SistemUser userToBlock = App.context.SistemUser.FirstOrDefault(systemUser => systemUser.Login == LoginTb.Text);
                            userToBlock.IsBlocked = true;
                            App.context.SaveChanges();    
                        }
                    }
                }
            }
        }

        //private void LoginBtn_Click_1(object sender, RoutedEventArgs e)
        //{

        //}
    }
}
    

