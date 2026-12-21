using System;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Movies
{
    public partial class ForgetPasswordPage : Page
    {
        MoviesEntities db = new MoviesEntities();
        public ForgetPasswordPage()
        {
            InitializeComponent();
        }

        private void Save_Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                User user = db.Users.FirstOrDefault(x => x.UserEmail == emailtext.Text);
                if (user == null)
                {
                    throw new Exception("Email doesn't Exisit");
                }
                else if (passwordtext.Text != confirmpasswordtext.Text)
                {
                    throw new Exception("Password Confirm is Incorrect . ");
                }
                else
                {
                    user.UserPassword = passwordtext.Text;
                    db.Users.AddOrUpdate(user);
                    db.SaveChanges();
                    LoginPage loginPage = new LoginPage();
                    NavigationService.Navigate(loginPage);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
