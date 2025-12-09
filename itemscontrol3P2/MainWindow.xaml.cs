using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;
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

namespace itemscontrol3P2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Product> Produkty { get; set; }
        public Product wybranyProdukt { get; set; }
        public MainWindow()
        {
           
              Produkty  =new ObservableCollection<Product> {
                new Product("Mleko", 4.99, "2025-12-05"),
                new Product("Mleko", 2.99, "2025-12-05"),
                new Product("Chleb", 2.99, "2025-12-06"),
                new Product("Dżem", 4.99, "2025-12-05"),
                new Product("Płatki", 9.99, "2025-12-05"),
                new Product("Jajka", 4.99, "2025-12-05"),
                new Product("Sok", 4.99, "2025-12-05"),
                new Product("Kawa", 12.99, "2025-12-05")
              };
            InitializeComponent();
            DataContext = this;


        }

        private void dodaj_Click(object sender, RoutedEventArgs e)
        {
            string nazwa = nazwatxt.Text;
            string data = datatxt.Text;
           if( double.TryParse(cenatxt.Text, out double cena))
            {
                Produkty.Add(new Product(nazwa, cena, data));
            }
            else
            {
                MessageBox.Show("zła cena");
            }
        }
    }
}