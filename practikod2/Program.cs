using practikod2;
using System.Text.RegularExpressions;

// טוען את ה-HTML מהאתר
var html = await Load("https://www.scrapethissite.com/pages/?utm_source=chatgpt.com");

// --- Singleton של HtmlHelper ---
var htmlTags = HtmlHelper.Instance.HtmlTags;          // כל התגיות הרגילות
var htmlVoidTags = HtmlHelper.Instance.HtmlVoidTags;  // תגיות VOID
var voidTags = new HashSet<string>(htmlVoidTags, StringComparer.OrdinalIgnoreCase);

// מוציאים את כל התגיות
var tagRegex = new Regex("(<.*?>)").Matches(html);
var tagStrings = tagRegex.Select(m => m.Value.Trim()).ToList();

// יוצרים את השורש של העץ
var root = new HtmlElement { Name = "root" };
var current = root;

// רשימה סופית של אלמנטים
List<HtmlElement> elements = new List<HtmlElement>();

foreach (var tagString in tagStrings)
{
    if (tagString.StartsWith("</"))
    {
        // תגית סוגרת - חזרה לרמה הקודמת
        if (current.Parent != null)
            current = current.Parent;
    }
    else
    {
        // מוציאים את שם התגית
        var nameMatch = Regex.Match(tagString, @"<\s*(\w+)");
        if (nameMatch.Success)
        {
            var tagName = nameMatch.Groups[1].Value;

            // --- בדיקה אם תגית חוקית או VOID ---
            bool isValidRegularTag = htmlTags.Contains(tagName, StringComparer.OrdinalIgnoreCase);
            bool isVoidTag = voidTags.Contains(tagName.ToLower()) || tagString.EndsWith("/>");

            if (isValidRegularTag || isVoidTag)
            {
                var element = new HtmlElement
                {
                    Name = tagName,
                    Parent = current
                };

                // מאפיינים
                var matches = new Regex(@"([^\s]*?)=""(.*?)""").Matches(tagString);
                foreach (Match match in matches)
                {
                    var attrName = match.Groups[1].Value;
                    var attrValue = match.Groups[2].Value;

                    if (attrName == "class")
                        element.Classes.AddRange(attrValue.Split(' ', StringSplitOptions.RemoveEmptyEntries));
                    else
                        element.Attributes[attrName] = attrValue;
                }

                // הקצאת ID אם קיים
                if (element.Attributes.TryGetValue("id", out string idValue))
                    element.Id = idValue;

                // עדכון קשרים בעץ
                element.Parent = current;
                current.Children.Add(element);
                elements.Add(element);

                // עדכון current רק אם לא מדובר בתגית VOID
                if (!isVoidTag)
                    current = element;
            }
        }
    }
}

// --- פונקציה לטעינת דף ---
static async Task<string> Load(string url)
{
    using HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    return await response.Content.ReadAsStringAsync();
}
