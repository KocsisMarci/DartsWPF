using System.Drawing.Imaging;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Security.Policy;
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

namespace DartsWPF
{
    public class Player
    {
      
        public int id { get; set; }

        public String name { get; set; }

        public String birth_date { get; set; }
        public int world_ch_won { get; set; }

        public String profile_url { get; set; }

        public String image_url { get; set; }


        public Player(int id, string name, string birth_date, int world_ch_won, string profile_url, string image_url)
        {
            this.id = id;
            this.name = name;
            this.birth_date = birth_date;
            this.world_ch_won = world_ch_won;
            this.profile_url = profile_url;
            this.image_url = image_url;
        }

    };


    public partial class MainWindow : Window
    {

        private readonly string url = "https://darts.sulla.hu/darts";
        private HttpClient client = new HttpClient();
        List<Player> jatekosok;
        
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }


        private async  void LoadPlayers() {
            try
            {
                jatekosok = await client.GetFromJsonAsync<List<Player>>(url);
                dataGrid.ItemsSource = jatekosok;
            }

            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }

        }
        private void kivalasztas(object sender, RoutedEventArgs e) {
                    if(dataGrid.SelectedItem is Player){
                        Player p = dataGrid.SelectedItem as Player;
                        kep.Source = new BitmapImage(new Uri(p.image_url));
                        nev.Content = p.name;
            }
        
        }


        private async void magamHozzaadasa(object sender, RoutedEventArgs e) {
            try
            {
                Player player = new Player(-1, "Kocsis Marcell", "2007-02-28", 0, "https://hu.wikipedia.org/wiki/The_Walking_Dead_(telev%C3%ADzi%C3%B3s_sorozat)", "https://static.wikia.nocookie.net/evans-city-quarentine/images/e/e2/Alpha_Mutant_Zombie.png/revision/latest?cb=20180512190050");
                var t = await client.PostAsJsonAsync(url, player);

                MessageBox.Show(await t.Content.ReadAsStringAsync());

                LoadPlayers();
            }

            catch (Exception ex) {
                MessageBox.Show($"{ex.Message}");
            }
        }


        private async void torles(object sender, RoutedEventArgs e) {
            try
            {
                if (dataGrid.SelectedItem is Player)
                {
                    Player player = (Player)dataGrid.SelectedItem;
                    var t = await client.DeleteAsync(url + $"/{player.id}");
                    LoadPlayers();
                }
            }

            catch (Exception ex) {
                MessageBox.Show($"{ex.Message}");
            }
        }


        private async void modosit(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dataGrid.SelectedItem is Player) {
                    Player player = (Player)dataGrid.SelectedItem;

                    Player thePlayer = new Player(player.id, player.name, player.birth_date,int.Parse(gyozelmek.Text), player.profile_url, player.image_url);
                        
                    var t = await client.PutAsJsonAsync(url + $"/{player.id}", thePlayer);
                    LoadPlayers();
                }

            }


            catch (Exception ex) {
                MessageBox.Show($"{ex.Message}");
            }
        }
    }
}