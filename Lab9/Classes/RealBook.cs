using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace Lab9
{
    // Реальний об'єкт: читає весь файл і ділить його на сторінки
    public class RealBook : IBook
    {
        private const int PageSize = 550;

        private readonly string text;
        private readonly List<int> pageStarts = new List<int>();

        public RealBook(string filePath)
        {
            Title = Path.GetFileNameWithoutExtension(filePath);
            text = File.ReadAllText(filePath);
            SplitIntoPages();
        }

        public string Title { get; private set; }

        public int PageCount
        {
            get { return pageStarts.Count; }
        }

        private void SplitIntoPages()
        {
            int start = 0;
            do
            {
                pageStarts.Add(start);
                int end = Math.Min(start + PageSize, text.Length);

                // не розриваємо слово між сторінками
                if (end < text.Length)
                {
                    int space = text.LastIndexOfAny(new[] { ' ', '\n' }, end, end - start);
                    if (space > start) end = space + 1;
                }
                start = end;
            }
            while (start < text.Length);
        }

        public string GetPage(int number)
        {
            if (number < 1 || number > PageCount)
            {
                throw new ArgumentOutOfRangeException(nameof(number));
            }

            int start = pageStarts[number - 1];
            int end = number < PageCount ? pageStarts[number] : text.Length;
            return text.Substring(start, end - start);
        }

        // повертає номери сторінок, на яких починається знайдене слово або фраза
        public List<int> Search(string phrase)
        {
            var pages = new List<int>();
            foreach (Match match in Regex.Matches(text, SearchPattern.Create(phrase), RegexOptions.IgnoreCase))
            {
                int index = pageStarts.BinarySearch(match.Index);
                int page = index >= 0 ? index + 1 : ~index;
                if (!pages.Contains(page)) pages.Add(page);
            }
            return pages;
        }
    }
}
