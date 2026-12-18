using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Darts_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string url = "https://darts.sulla.hu/darts";
        public HttpClient client = new HttpClient();
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }

        private async Task LoadPlayers()
        {
            try
            {
                var data = await client.GetFromJsonAsync<List<Darts_Player>>(url);
                dataGrid.ItemsSource = data;
            }
            catch(OperationCanceledException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void kijeloles(object sender, SelectionChangedEventArgs e)
        {
            if(dataGrid.SelectedItem is Darts_Player)
            {
                try
                {
                    Darts_Player d = dataGrid.SelectedItem as Darts_Player;
                    kep.Source = new BitmapImage(new Uri(d.image_url));
                    nev.Content = d.name;
                }
                catch(UriFormatException ex)
                {
                    MessageBox.Show($"{ex.Message}");
                }
            }
        }

        private async void uj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Darts_Player ujjatekos = new Darts_Player(-1, "Gerwyn Price", "2007-07-02", 0, "https://i.eurosport.com/2026/11/23/image-d906be61-2744-4a31-a61c-8d815d307d04-68-310-310.jpeg", "https://i.eurosport.com/2026/11/23/image-d906be61-2744-4a31-a61c-8d815d307d04-68-310-310.jpeg");
                var r = await client.PostAsJsonAsync(url, ujjatekos);
            }
            catch (OperationCanceledException ex)
            {
                MessageBox.Show(ex.Message);
            }
            LoadPlayers();
        }

        private async void torles_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Darts_Player)
            {
                try
                {
                    Darts_Player d = dataGrid.SelectedItem as Darts_Player;
                    var r = await client.DeleteAsync(url + $"/{d.id}");
                }
                catch (UriFormatException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                LoadPlayers();
            }
        }

        private async void modositas_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Darts_Player)
            {
                try
                {
                    Darts_Player d = dataGrid.SelectedItem as Darts_Player;
                    var r = await client.PutAsJsonAsync(url + $"/{d.id}", d);
                }
                catch (UriFormatException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                LoadPlayers();
            }
        }

        private async void frissites_Click(object sender, RoutedEventArgs e)
        {
            LoadPlayers();
        }
    }
}