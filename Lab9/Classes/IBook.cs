using System.Collections.Generic;

namespace Lab9
{
    public interface IBook
    {
        string Title { get; }
        int PageCount { get; }
        string GetPage(int number);
        List<int> Search(string phrase);
    }
}
