using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Net;
using System.Timers;

namespace Parser
{
    internal class Program
    {
        public static float TimeUpdate = 60;
        public static int Month = 1;
        public static string Url = "https://pspu.ru/about_the_university/news/";
        public static string DebugFile = "debug.txt";
        public static List<News> News = new List<News>();
        public static Stream StreamFile = File.Create(DebugFile);
        public static TextWriterTraceListener Listener = new TextWriterTraceListener(StreamFile);
        public static System.Timers.Timer Timer;

        public static async Task Main(string[] args)
        {
            Trace.Listeners.Add(Listener);
            Trace.AutoFlush = true;

            Console.WriteLine("Введите частоту обновления контента");
            string timeUpdate = Console.ReadLine();
            if (timeUpdate != "")
                TimeUpdate = Convert.ToInt32(timeUpdate);

            Console.WriteLine("Введите период выбранного контента");
            string period = Console.ReadLine();
            if (period != "")
                Month = Convert.ToInt32(period);

            Timer = new System.Timers.Timer(TimeUpdate * 1000);
            Timer.Elapsed += TimerTick;
            Timer.Start();

            Console.Read();
            Trace.Flush();
        }

        public static void TimerTick(object sender, ElapsedEventArgs e)
        {
            SyncGetContent();
        }

        public static async void SyncGetContent()
        {
            string Content = await GetContent();
            ParseContent(Content);
        }

        public static async Task<string> GetContent()
        {
            Trace.WriteLine(DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy") + ": выполнение запроса");
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
                using(HttpWebResponse response = (HttpWebResponse) await request.GetResponseAsync())
                {
                    using(StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        string Content = await reader.ReadToEndAsync();
                        Trace.WriteLine(DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy") + ": получение контента");
                        return Content;
                    }
                }
            }
            catch(Exception e)
            {
                Trace.WriteLine(DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy") + ": ошибка выполнения запроса" + e.Message);
                return null;
            }
        }

        public static void ParseContent(string content)
        {
            try
            {
                Trace.WriteLine(DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy") + ": парсинг полученного контента");

                HtmlDocument Doc = new HtmlDocument();
                Doc.LoadHtml(content);

                var Document = Doc.DocumentNode;
                var ListNews = Document.SelectNodes("//div[@class='news__desc']");

                foreach(var ItemsNews in ListNews)
                {
                    string Name = ItemsNews.SelectSingleNode(".//h5")?.InnerText ?? "";
                    string Description = ItemsNews.SelectSingleNode(".//p")?.InnerText ?? "";
                    string Date = ItemsNews.SelectSingleNode(".//div[@class='news__date']")?.InnerText ?? "";
                    string Src = ItemsNews.SelectSingleNode(".//a")?.GetAttributeValue("href", "none") ?? "";

                    Trace.WriteLine(Src);

                    DateTime DateNew = DateTime.Parse(Date);
                    if (DateNew.Month != Month) continue;

                    News.Add(new Common.News(
                        Name,
                        Description,
                        DateNew,
                        Src));
                }
            }
            catch(Exception e)
            {
                Trace.WriteLine(DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy") + ": ошибка парсинга" + e.Message);
            }
        }
    }
}
