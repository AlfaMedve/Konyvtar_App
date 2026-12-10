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
using NetworkHelper;
using MySqlConnector;
using System.Data;

namespace Konyvtar_App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string connString = "server=localhost;user=root;password=;database=konyvtar_db";
        List<string> mufaj = new List<string>();
        public MainWindow()
        {
            InitializeComponent();
        }
        private bool szamE()
        {
            return szamE();
        }
    }
}
