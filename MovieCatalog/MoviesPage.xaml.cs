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
    public partial class MoviesPage : Page
    {
        MoviesEntities db = new MoviesEntities();
        public MoviesPage()
        {
            InitializeComponent();
            MoviesDG.ItemsSource = db.Movies.Select(x => new {x.MovieID,x.MovieCategory,x.MovieName}).ToList();
        }

        private void Filter_Button_Click(object sender, RoutedEventArgs e)
        {
            if (CategoryItem.Text == "All")
                MoviesDG.ItemsSource = db.Movies.Select(x => new { x.MovieID, x.MovieCategory, x.MovieName }).ToList();

            MoviesDG.ItemsSource = db.Movies.Where(x => x.MovieCategory == CategoryItem.Text)
                                            .Select(x => new { x.MovieID, x.MovieCategory, x.MovieName });
        }
    }
}
