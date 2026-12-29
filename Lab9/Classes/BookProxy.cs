using System;
using System.Collections.Generic;
using System.IO;

namespace Lab9
{
    // Заступник: створює реальну книгу лише за потреби та кешує результати
    public class BookProxy : IBook
    {
        private readonly string filePath;
        private readonly Dictionary<int, string> pageCache = new Dictionary<int, string>();
        private readonly Dictionary<string, List<int>> searchCache =
            new Dictionary<string, List<int>>(StringComparer.CurrentCultureIgnoreCase);
        private RealBook realBook;

        public BookProxy(string filePath)
        {
            this.filePath = filePath;
        }

        public bool IsLoaded
        {
            get { return realBook != null; }
        }

        public int CachedPages
        {
            get { return pageCache.Count; }
        }

        public int CacheHits { get; private set; }

        public string Title
        {
            get { return Path.GetFileNameWithoutExtension(filePath); }
        }

        public int PageCount
        {
            get { return Book.PageCount; }
        }

        private RealBook Book
        {
            get { return realBook ?? (realBook = new RealBook(filePath)); }
        }

        public string GetPage(int number)
        {
            string page;
            if (pageCache.TryGetValue(number, out page))
            {
                CacheHits++;
                return page;
            }

            page = Book.GetPage(number);
            pageCache.Add(number, page);
            return page;
        }

        public List<int> Search(string phrase)
        {
            if (string.IsNullOrWhiteSpace(phrase))
            {
                return new List<int>();
            }

            string key = phrase.Trim();
            List<int> pages;
            if (searchCache.TryGetValue(key, out pages))
            {
                CacheHits++;
            }
            else
            {
                pages = Book.Search(key);
                searchCache.Add(key, pages);
            }
            return new List<int>(pages);
        }
    }
}
