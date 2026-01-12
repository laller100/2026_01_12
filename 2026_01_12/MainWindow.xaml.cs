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

namespace _2026_01_12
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

        private void ellenoriz_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (int.Parse(doboz1.Text > 0))
                    MessageBox.Show("A szám pozi");
                else
                    MessageBox.Show("A szám negatív");
            }
            catch
            {

            }
        }
    }
}
