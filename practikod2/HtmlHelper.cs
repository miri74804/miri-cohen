using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace practikod2
{
    internal class HtmlHelper
    {
        private static readonly HtmlHelper _instance = new HtmlHelper();
        public static HtmlHelper Instance => _instance;
        public string[] HtmlTags { get; set; }
        public string[] HtmlVoidTags { get; set; }

        private HtmlHelper()
        {
            var content1 = File.ReadAllText("data/HtmlTags.json");
            var content2 = File.ReadAllText("data/HtmlVoidTags.json");

            HtmlTags = JsonSerializer.Deserialize<string[]>(content1);
            HtmlVoidTags = JsonSerializer.Deserialize<string[]>(content2);
        }
    }
}
