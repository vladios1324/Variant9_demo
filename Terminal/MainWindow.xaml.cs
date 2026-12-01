using Common;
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

namespace Terminal
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<News> News = new List<News>();
        public MainWindow()
        {
            InitializeComponent();
            LoadNews();
        }

        public void LoadNews()
        {
            ParentNews.Items.Clear();
            foreach (News Item in News)
                ParentNews.Items.Add(Item);
        }
    }
}