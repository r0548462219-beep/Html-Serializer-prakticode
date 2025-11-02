//using System;
//using System.IO;
//using System.Text.Json;

//class HtmlHelper
//{
//    private static readonly HtmlHelper _instance = new HtmlHelper();
//    public static HtmlHelper Instance => _instance;

//    public string[] AllTags { get; set; }
//    public string[] SelfClosingTags { get; set; }

//    private HtmlHelper()
//    {
//        AllTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlTags.json"));
//        SelfClosingTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlVoidTags.json"));
//    }
//}


using System;
using System.IO;
using System.Text.Json;

namespace praktiCode_2
{
    internal class HtmlHelper
    {
        // === SINGLETON אמיתי ===
        private static readonly Lazy<HtmlHelper> _instance = new Lazy<HtmlHelper>(() => new HtmlHelper());
        public static HtmlHelper Instance => _instance.Value;

        public string[] AllTags { get; private set; }
        public string[] SelfClosingTags { get; private set; }

        private HtmlHelper()
        {
            try
            {
                AllTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlTags.json"));
                SelfClosingTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlVoidTags.json"));

            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ שגיאה בטעינת קובצי JSON: {ex.Message}");
                AllTags = Array.Empty<string>();
                SelfClosingTags = Array.Empty<string>();
            }
        }
    }
}


