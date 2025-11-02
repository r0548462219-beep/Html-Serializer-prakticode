using praktiCode_2;
using System.Text.RegularExpressions;
using System.Text.Json;

var html = @"
<div id=""main"" class=""container"">
    <div class=""content"">
        <p class=""class-name"">Paragraph 1</p>
        <p class=""class-name"">Paragraph 2</p>
    </
";

// ניקוי רווחים מיותרים
var cleanHtml = Regex.Replace(html, @"[ \t]+", " ");

// ----------- שינוי עיקרי --------------
// חלוקה למחרוזות של תגיות וטקסט פנימי
var htmlLines = cleanHtml
    .Split(new[] { '<', '>' }, StringSplitOptions.RemoveEmptyEntries)
    .Select(s => s.Trim())
    .Where(s => !string.IsNullOrEmpty(s));

// ------------------- יצירת עץ HTML -------------------
var root = new HtmlElement("root"); // אובייקט שורש
var current = root;                 // האלמנט הנוכחי בלולאה
var htmlHelper = HtmlHelper.Instance;

foreach (var line in htmlLines)
{
    var trimmed = line.Trim();
    if (string.IsNullOrEmpty(trimmed)) continue;

    string firstWord = trimmed.Split(' ')[0];

    if (firstWord.StartsWith("/"))
    {
        if (current.Parent != null)
            current = current.Parent;
        continue;
    }

    if (htmlHelper.AllTags.Contains(firstWord))
    {
        var newElement = new HtmlElement(firstWord);

        var matches1 = Regex.Matches(trimmed, @"([^\s]*?)=""(.*?)""");
        foreach (Match m in matches1)
        {
            string key = m.Groups[1].Value;
            string value = m.Groups[2].Value;

            newElement.Attributes.Add($"{key}=\"{value}\"");

            if (key == "id")
                newElement.Id = value;
            else if (key == "class")
                newElement.Classes = value.Split(' ').ToList();
        }

        current.AddChild(newElement);

        if (!trimmed.EndsWith("/") && !htmlHelper.SelfClosingTags.Contains(firstWord))
            current = newElement;

        continue;
    }

    current.InnerHtml.Add(trimmed);
}

// ------------------- בדיקה של FindBySelector -------------------
var selector = Selector.FromCssQuery("div p.class-name");
var matches = root.FindBySelector(selector);

Console.WriteLine("\n Elements:\n");
foreach (var el in matches)
{
    Console.WriteLine($"<{el.Name}" +
                      (el.Id != null ? $" id=\"{el.Id}\"" : "") +
                      (el.Classes.Count > 0 ? $" class=\"{string.Join(' ', el.Classes)}\"" : "") +
                      ">");
}

// ------------------- פונקציות -------------------
async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    return await response.Content.ReadAsStringAsync();
}

void PrintHtmlTree(HtmlElement element, int level = 0)
{
    string indent = new string(' ', level * 2);
    Console.WriteLine($"{indent}<{element.Name}" +
        (element.Id != null ? $" id=\"{element.Id}\"" : "") +
        (element.Classes.Count > 0 ? $" class=\"{string.Join(' ', element.Classes)}\"" : "") +
        ">");

    foreach (var text in element.InnerHtml)
        Console.WriteLine($"{indent}  {text}");

    foreach (var child in element.Children)
        PrintHtmlTree(child, level + 1);

    Console.WriteLine($"{indent}</{element.Name}>");
}


