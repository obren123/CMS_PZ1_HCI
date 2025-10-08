using CMS_StreetFood.Common;
using CMS_StreetFood.Windows;
using Notification.Wpf;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Serialization;

namespace CMS_StreetFood
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        #region Initialize
        private const string usersFilePath = "../../DataBase/users.xml"; 
        private List<User> users;
        private NotificationManager notificationManager;
        public MainWindow()
        {
            InitializeComponent();
            LoadUsers();
            txbUsername.Text = "Input Username";
            var bc = new BrushConverter();
            txbUsername.Foreground = (Brush)bc.ConvertFrom("#717286");
            notificationManager = new NotificationManager();


        }
        private void LoadUsers()
        {
            if (File.Exists(usersFilePath))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<User>));
                using (FileStream stream = new FileStream(usersFilePath, FileMode.Open))
                {
                    users = (List<User>)serializer.Deserialize(stream);
                }
            }
            else
            {

                users = new List<User>
                {
                    new User { Username = "admin", Password = "admin123", Role = UserRole.Admin },
                    new User { Username = "guest", Password = "guest123", Role = UserRole.Visitor }
                };
            }
        }
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
        #endregion

        #region ExitBtn
        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                SaveUsers();
                this.Close();
            }
            
        }
        private void SaveUsers()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<User>));
            using (FileStream stream = new FileStream(usersFilePath, FileMode.Create))
            {
                serializer.Serialize(stream, users);
            }
        }
        #endregion

        

        #region LogInBtn
        private void LogInBtn_Click(object sender, RoutedEventArgs e)
        {
            string username = txbUsername.Text;
            string password = txbPassword.Password;

            if (ValidateFormData())
            {
                // proveri da li korisnik postoji
                User user = users.Find(u => u.Username == username);

                if (user == null)
                {
                    // username ne postoji
                    UsernameErrorLabel.Content = "Username not found!";
                    txbUsername.Text = "";
                    txbUsername.BorderBrush = Brushes.Red;

                    // reset password error
                    PasswordErrorLabel.Content = "";
                    txbPassword.BorderBrush = Brushes.Black;
                    txbPassword.Clear();
                }
                else if (user.Password != password)
                {
                    // username postoji, ali lozinka je pogrešna
                    PasswordErrorLabel.Content = "Invalid password!";
                    txbPassword.Clear();
                    txbPassword.BorderBrush = Brushes.Red;

                    // reset username error
                    UsernameErrorLabel.Content = "";
                    txbUsername.BorderBrush = Brushes.Black;
                }
                else
                {
                    // sve tačno -> otvori TableWindow
                    TableWindow tableWindow = new TableWindow(user);
                    tableWindow.Show();
                    Close();
                }
            }
        }

        #endregion

        #region ValidateFormData
        private bool ValidateFormData()
        {
            bool isValid = true;
            if (Application.Current.MainWindow is MainWindow main)
            {

                if (txbUsername.Text.Trim().Equals(string.Empty) || txbUsername.Text.Trim().Equals("Input Username"))
                {
                    isValid = false;
                    UsernameErrorLabel.Content = "Field cannot be left empty!";
                    txbUsername.BorderBrush = Brushes.Red;
                }
                else
                {
                    UsernameErrorLabel.Content = string.Empty;
                    txbUsername.BorderBrush = Brushes.Black;
                }

                if (txbPassword.SecurePassword.Length == 0)
                {
                    isValid = false;
                    PasswordErrorLabel.Content = "Field cannot be left empty!";
                    txbPassword.BorderBrush = Brushes.Red;
                }
                else
                {
                    PasswordErrorLabel.Content = string.Empty;
                    txbPassword.BorderBrush = Brushes.Black;
                }

            }
            return isValid;
        }
        #endregion

        #region GotFocus/LostFocus
        private void txbUsername_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txbUsername.Text.Trim().Equals("Input Username"))
            {
                txbUsername.Text = "";
                txbUsername.Foreground = Brushes.Black;
            }
            UsernameErrorLabel.Content = "";
            txbUsername.BorderBrush = Brushes.Black;
        }

        private void txbUsername_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txbUsername.Text.Trim().Equals(string.Empty))
            {
                txbUsername.Text = "Input Username";
                var bc = new BrushConverter();
                txbUsername.Foreground = (Brush)bc.ConvertFrom("#717286");
                
            }

        }

        private void txbPassword_GotFocus(object sender, RoutedEventArgs e)
        {
            PasswordErrorLabel.Content = "";
            txbPassword.BorderBrush = Brushes.Black;

        }
        #endregion

    }
}
