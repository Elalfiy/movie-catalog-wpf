using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Movies
{
    public partial class LoginPage : Page
    {
        MoviesEntities db = new MoviesEntities();
        public LoginPage()
        {
            InitializeComponent();
        }
        private void UseDemo_Click(object sender, RoutedEventArgs e)
        {
            emailtext.Text = "youssefelalfiy1@gmail.com";
            passwordtext.Password = "123456";
        }


        private void SignUp_Button_click(object sender, RoutedEventArgs e)
        {
            SignUpPage signUpPage = new SignUpPage();
            NavigationService.Navigate(signUpPage);
        }

        private void ForgetPassword_Button_Click(object sender, RoutedEventArgs e)
        {
            ForgetPasswordPage forgetPasswordPage = new ForgetPasswordPage();
            NavigationService.Navigate(forgetPasswordPage);
        }

        private void Login_Button_Click(object sender, RoutedEventArgs e)
        {
            
            var verify = db.Users.FirstOrDefault(s => s.UserEmail == emailtext.Text && s.UserPassword == passwordtext.Password);

           
            if (emailtext.Text == "admin" && passwordtext.Password == "123456")
            {
                AdminPage adminPage = new AdminPage();
                NavigationService.Navigate(adminPage);
            }
            else if (verify != null)
            {
                MoviesPage moviesPage = new MoviesPage();
                NavigationService.Navigate(moviesPage);
            }
            else
            {
                MessageBox.Show("Error The Email or Password is incorrect !");
            }

        }

    }
}
