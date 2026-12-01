using Common;
using Newtonsoft.Json;
using System.Net;
using System.Net.Sockets;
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

        public void GetContent()
        {
            IPAddress iPAddress = IPAddress.Parse("127.0.0.1");
            IPEndPoint endPoint = new IPEndPoint(iPAddress, 5000);
            Socket Socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            Socket.Connect(endPoint);

            if(Socket.Connected)
            {
                Command Command = new Command { Message = "start" };
                string StrCommand = JsonConvert.SerializeObject(Command);
                byte[] Bytes = Encoding.UTF8.GetBytes(StrCommand);
                Socket.Send(Bytes);

                byte[] Buffer = new byte[409600];
                int ByteLength = Socket.Receive(Buffer);
                string Respones = Encoding.UTF8.GetString(Buffer, 0, ByteLength);

                News = JsonConvert.DeserializeObject<List<News>>(Respones);

                LoadNews();
            }

            Socket.Close();
        }

        private void Get(object sender, RoutedEventArgs e)
        {
            GetContent();
        }
    }
}