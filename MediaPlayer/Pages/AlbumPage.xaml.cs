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
using MediaPlayer.Classes;

namespace MediaPlayer
{
    /// <summary>
    /// Логика взаимодействия для AlbumPage.xaml
    /// </summary>
    public partial class AlbumPage : Page
    {
        public AlbumPage()
        {
            InitializeComponent();

            lvAlbumMainTable.Items.Clear();
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            List<Album> albums = new List<Album>();
            albums.Add(new Album("Album1", "Artist1"));

            for (int i = 1; i <= 20; i++)
            {
                albums.Add(new Album($"Album{i}", $"Artist{i}"));
            }

            lvAlbumMainTable.ItemsSource = albums;
        }

        //private void StackPanel_MouseEnter(object sender, MouseEventArgs e)
        //{
            
        //}
    }
}
