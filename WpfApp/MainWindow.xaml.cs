using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int attemptCount = 0;
        const int maxAttempts = 3;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnLoginClick(object sender, RoutedEventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password;

            //checks name is empty or not
            if (string.IsNullOrWhiteSpace(name))
            {
                lblMessage.Foreground = Brushes.Yellow;
                lblMessage.Text = "Name is required";
                return;
            }
            //checks email fileld is empty or not
            if (string.IsNullOrWhiteSpace(email))
            {
                lblMessage.Foreground = Brushes.Yellow;
                lblMessage.Text = "email is required";
                return;
            }

            // email validation
            if (!IsValidEmail(email))
            {
                lblMessage.Foreground = Brushes.Red;
                lblMessage.Text = "Invalid email format";
                return;
            }

            //password validation
            if (!IsValidPassword(password))
            {
                lblMessage.Foreground = Brushes.Red;
                lblMessage.Text = "Password must be 6+ chars, include number & special character";
                return;
            }

            // hardcode login credentials
            if (name == "Narendra" && email == "Narendra@gmail.com" && password == "narendra@123")
            {
                lblMessage.Foreground = Brushes.Green;
                lblMessage.Text = "Login Successful";
                attemptCount = 0;
            }
            else
            {
                attemptCount++;

                if (attemptCount >= maxAttempts)
                {
                    lblMessage.Foreground = Brushes.Red;
                    lblMessage.Text = "Login disabled after 3 failed attempts!";
                    btnLogin.IsEnabled = false;
                }
                else
                {
                    lblMessage.Foreground = Brushes.Red;
                    lblMessage.Text = $"Login Failed. Number of Attempts left: {maxAttempts - attemptCount}";
                }
            }
        }

        // email validation method(like name@gmail.com)
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        //password validation method checks the password is greater than 6 haracter and at least one special char and number
        private bool IsValidPassword(string password)
        {
            string pattern = @"^(?=.*[0-9])(?=.*[\W_]).{6,}$";
            return Regex.IsMatch(password, pattern);
        }
    }
}