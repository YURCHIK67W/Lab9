using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Lab9
{
    public static class SearchPattern
    {
        // слова фрази можуть бути розділені будь-якими пробілами чи переносами рядків
        public static string Create(string phrase)
        {
            string[] words = phrase.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(@"\s+", words.Select(Regex.Escape));
        }
    }
}
