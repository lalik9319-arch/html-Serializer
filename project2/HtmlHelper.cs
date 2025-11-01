using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace project2
{
    internal class HtmlHelper
    {
        private readonly static HtmlHelper _instance = new HtmlHelper("Data/HtmlTags.json", "Data/HtmlVoidTags.json");
        public static HtmlHelper Instance => _instance;
        public string[] HtmlTags { get; private set; }
        public string[] NoClosingTags { get; private set; }

        private HtmlHelper(string allTagsPath, string noClosingTagsPath)
        {
            // קריאת קובץ התגיות הרגילות
            var allTagsJson = File.ReadAllText(allTagsPath);
            HtmlTags = JsonSerializer.Deserialize<string[]>(allTagsJson);

            // קריאת קובץ התגיות שלא דורשות סגירה
            var noCloseJson = File.ReadAllText(noClosingTagsPath);
            NoClosingTags = JsonSerializer.Deserialize<string[]>(noCloseJson);
        }

    }
}
