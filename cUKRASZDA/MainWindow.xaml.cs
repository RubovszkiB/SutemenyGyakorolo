using Microsoft.Win32;
using System.IO;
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
namespace cUKRASZDA
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        static List<Sutemeny> sutemenyek = new List<Sutemeny>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter =
                "Text fájlok (*.txt)|*.txt|" +
                "Json fájlok (*.json)|*.json|" +
                "Minden fájl (*.*)|*.*";
            ofd.FilterIndex = ofd.Filter.Length - 1;
            ofd.Title = "Szövegfájl kiválasztása";
            try
            {
                if (ofd.ShowDialog() == true)
                {
                    sutemenyek.Clear();
                    StreamReader sr = new StreamReader(ofd.FileName);
                    while (!sr.EndOfStream)
                    {
                        string[] temp = sr.ReadLine().Split(';');
                        sutemenyek.Add(new Sutemeny(temp[0], int.Parse(temp[1])));
                    }
                    sr.Close();
                    sutieng.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}