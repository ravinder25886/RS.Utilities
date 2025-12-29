using HtmlAgilityPack;

namespace RS.Utilities.Helpers;
public class HtmlHelper
{
    public static string StripHtml(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return string.Empty;
        }

        HtmlDocument doc = new HtmlDocument();
        doc.LoadHtml(html);

        // Remove script/style tags
        foreach (var script in doc.DocumentNode.SelectNodes("//script|//style") ?? Enumerable.Empty<HtmlNode>())
        {
            script.Remove();
        }

        return doc.DocumentNode.InnerText
                  .Replace("\n", " ")
                  .Replace("\r", " ")
                  .Trim();
    }
}
