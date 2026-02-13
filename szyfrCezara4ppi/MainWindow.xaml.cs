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

namespace szyfrCezara4ppi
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

        private void szyfruj_Click(object sender, RoutedEventArgs e)
        {
            string tjawny= tekstjawnytxt.Text;
            int klucz;
            if (!int.TryParse(klucztxt.Text, out klucz))
            {
                klucz = 0;  //wg polecenia dla aplikacji wpf,
                            //w konsoli klucz zawsze ma być podany jako liczba
            }
            szyfrogram.Text = cezar(tjawny, klucz);
            
        }

        private string cezar(string jawny, int klucz)
        {
            string szyfrogram = "";
            klucz = klucz % 26;
            for (int i = 0;i<jawny.Length; i++)
            {
                if (jawny[i]==' ')
                {
                    szyfrogram += " ";
                }
                else
                {
                    szyfrogram += (char)(((int)jawny[i] - 97 + klucz +26) % 26 + 97);
                }
                   
            }
            return szyfrogram;
        }
    }
}