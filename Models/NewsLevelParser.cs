namespace RotoMonsterUI
{
    public static class NewsLevelParser
    {
        public static bool TryParse(string value, out NewsLevel level)
        {
            level = NewsLevel.Low;
            var v = (value ?? "").Trim();
            if (v.Length == 0) return false;
            switch (v.ToUpperInvariant())
            {
                case "L": level = NewsLevel.Low; return true;
                case "M": level = NewsLevel.Medium; return true;
                case "H": level = NewsLevel.High; return true;
            }
            return System.Enum.TryParse<NewsLevel>(v, true, out level);
        }
    }
}
