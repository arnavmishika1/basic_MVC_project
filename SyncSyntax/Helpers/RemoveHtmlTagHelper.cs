using System.Text.RegularExpressions;

namespace SyncSyntax.Helpers
{
    public static class RemoveHtmlTagHelper
    {
        // We will pass content and it will remove tags from and give simple text.
        public static string RemoveHtmlTags(string input)
        {
            return Regex.Replace(input, "<.*?>|&.*?;", string.Empty);
        }
    }
}
