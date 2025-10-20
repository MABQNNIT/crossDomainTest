namespace Star.CrossDomainTest.Common.Teleporter.Import
{
    internal static class Extensions
    {
        public static string Bracketize(this string input)
        {
            return string.Join(".", input.Replace("[", "").Replace("]", "").Split('.').Select(x => $"[{x}]"));
        }

        public static string TrimEnd(this string input, string trimString)
        {
            if (input.EndsWith(trimString))
            {
                return input.Remove(input.Length - trimString.Length);
            }
            else
            {
                return input;
            }
        }
    }
}
