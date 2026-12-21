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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Movies
{
    /// <summary>
    /// Interaction logic for AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        MoviesEntities db = new MoviesEntities();
        public AdminPage()
        {
            InitializeComponent();
            AdDatagrid.ItemsSource = db.Movies.ToList();
        }

        private void Add_Button_Click(object sender, RoutedEventArgs e)
        {
            int year;
            if (!int.TryParse(yeartext.Text, out year) || string.IsNullOrWhiteSpace(nametext.Text))
            {
                MessageBox.Show("Enter the movie name and a valid year");
                return;
            }

            Movy rec = new Movy();
            rec.MovieName = nametext.Text;
            rec.MovieCategory = categorytext.Text;
            rec.MovieYear = year;
            rec.MovieProducer = producertext.Text;
            db.Movies.Add(rec);
            db.SaveChanges();
            AdDatagrid.ItemsSource = db.Movies.ToList();
            MessageBox.Show("Added Successfully");
        }

        private void Delete_Button_Click(object sender, RoutedEventArgs e)
        {
            int textfromid;
            if (!int.TryParse(idtext.Text, out textfromid))
            {
                MessageBox.Show("Enter a valid id");
                return;
            }

            Movy rec = db.Movies.FirstOrDefault(x => x.MovieID == textfromid);
            if (rec == null)
            {
                MessageBox.Show("This movie doesn't exist");
                return;
            }

            db.Movies.Remove(rec);
            db.SaveChanges();
            AdDatagrid.ItemsSource = db.Movies.ToList();
            MessageBox.Show("Deleted Successfully");
        }
    }
}
