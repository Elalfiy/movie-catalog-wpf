using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Movies
{
    public partial class SignUpPage : Page
    {
        MoviesEntities db = new MoviesEntities();
        public SignUpPage()
        {
            InitializeComponent();
        }

        private void SignUp_Button_click(object sender, RoutedEventArgs e)
        {
            try
            {
                User rec = new User();
                rec.UserName = nametext.Text;
                rec.UserEmail = emailtext.Text;
                rec.UserPassword = passwordtext.Text;
                if (string.IsNullOrWhiteSpace(nametext.Text) || string.IsNullOrWhiteSpace(emailtext.Text) || string.IsNullOrWhiteSpace(passwordtext.Text))
                {
                    throw new Exception("Cannot SignUp With Null Values");
                }
                else if (passwordtext.Text != confirmpasstext.Text)
                {
                    throw new Exception("Password Confirm is Incorrect !");
                }
                else
                {
                    db.Users.Add(rec);
                    db.SaveChanges();
                    LoginPage loginPage = new LoginPage();
                    NavigationService.Navigate(loginPage);
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                MessageBox.Show(msg);
            }
        }

        private void Back_Button_click(object sender, RoutedEventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            NavigationService.Navigate(loginPage);
        }
    }
}
