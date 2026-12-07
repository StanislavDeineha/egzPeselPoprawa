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

namespace Paszporty
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }


        private void PoleNumer_LostFocus_1(object sender, RoutedEventArgs e)
        {
            var text = PoleNumer.Text;

            string urlPerson = $"pack://application:,,,/Assets/{text}-zdjecie.jpg";
            string urlOdcisk = $"pack://application:,,,/Assets/{text}-odcisk.jpg";

            try
            {
                BitmapImage PersonBitMap = new BitmapImage(new Uri(urlPerson));

                BitmapImage OdciskBitMap = new BitmapImage(new Uri(urlOdcisk));

                PersonImage.Source = PersonBitMap;
                OdciskImage.Source = OdciskBitMap;
            }
            catch (System.IO.IOException)
            {
                PersonImage.Source = null;
                OdciskImage.Source = null;
            }


        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            string numer = PoleNumer.Text;
            string imie = Imie.Text;
            string nazwisko = Nazwisko.Text;

            string kolorOczu = "";

            if (radionieb.IsChecked == true)
            {
                kolorOczu = "niebieskie";
            }
            else if (radioziel.IsChecked == true)
            {
                kolorOczu = "zielone";
            }
            else if (radionpiw.IsChecked == true)
            {
                kolorOczu = "piwne";
            }
            
            if (PoleNumer.Text != string.Empty && Imie.Text != string.Empty && Nazwisko.Text != string.Empty)
            {
                string message = $"{imie} {nazwisko} kolor oczu {kolorOczu}";

                MessageBox.Show(message, "Dane paszportowe",
        MessageBoxButton.OK,
        MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Wprowadz Dane");
            }
        }
    }
}