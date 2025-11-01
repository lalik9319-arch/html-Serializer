using project2;
using System.Text.RegularExpressions;
async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    return html;
}
var html = await Load("https://hebrewbooks.org/beis");
var cleanhtml = new Regex("\\s").Replace(html, "");
var htmlLines = new Regex("<(.*?)>").Split(html).Where(s => s.Length > 0);

var root = new HtmlElement { Name = "root" };
var current = root;

foreach (var line in htmlLines)
{
    // חיתוך המילה הראשונה (שם תגית או תוכן)
    var parts = line.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
    var firstWord = parts[0];
    var rest = parts.Length > 1 ? parts[1] : "";

    // 1. סוף HTML
    if (firstWord == "html/") break;

    // 2. תגית סוגרת
    if (firstWord.StartsWith("/"))
    {
        if (current.Parent != null)
            current = current.Parent;
        continue;
    }

    // 3. תגית רגילה
    if (HtmlHelper.Instance.HtmlTags.Contains(firstWord))
    {
        var newElement = new HtmlElement
        {
            Name = firstWord,
            Parent = current
        };
        var matches = new Regex("[^\\s]*?=\"(.*?)\"").Matches(rest);
        foreach (Match match in matches)
        {
            string fullAttr = match.Value; // כולל שם וערך, למשל: id="my-id"
            newElement.Attributes.Add(fullAttr);

            // אם רוצים לזהות Id ו-Class מתוך fullAttr
            var idMatch = Regex.Match(fullAttr, @"id=""(.*?)""");
            if (idMatch.Success) newElement.Id = idMatch.Groups[1].Value;

            var classMatch = Regex.Match(fullAttr, @"class=""(.*?)""");
            if (classMatch.Success)
                newElement.Classes = classMatch.Groups[1].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        // הוספה לילדים
        current.Children.Add(newElement);

        // בדיקה אם self-closing
        bool selfClosing = rest.EndsWith("/") || HtmlHelper.Instance.NoClosingTags.Contains(firstWord);
        if (!selfClosing)
            current = newElement;
    }
    else
    {
        // 4. טקסט פנימי
        current.InnerHtml += line;
    }
}
Console.WriteLine(html); // כאן תראי את ה-html המקורי

// דוגמה: מחפש div עם class="popup"
var selector1 = Selector.FromString("div.popup");

// דוגמה: מחפש div עם id="popupForm"
var selector2 = Selector.FromString("div#popupForm");

// דוגמה: מחפש button עם class="btn cancel"
var selector3 = Selector.FromString("button.btn.cancel");
var result1 = HtmlQuery.FindBySelector(root, selector1);
var result2 = HtmlQuery.FindBySelector(root, selector2);
var result3 = HtmlQuery.FindBySelector(root, selector3);

Console.WriteLine($"Found div.popup: {result1.Count}");
foreach (var el in result1)
    Console.WriteLine($"Tag: {el.Name}, Id: {el.Id}, Classes: {string.Join(", ", el.Classes)}");

Console.WriteLine($"Found div#popupForm: {result2.Count}");
foreach (var el in result2)
    Console.WriteLine($"Tag: {el.Name}, Id: {el.Id}, Classes: {string.Join(", ", el.Classes)}");

Console.WriteLine($"Found button.btn.cancel: {result3.Count}");
foreach (var el in result3)
    Console.WriteLine($"Tag: {el.Name}, Id: {el.Id}, Classes: {string.Join(", ", el.Classes)}");