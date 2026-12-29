using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab9
{
    public partial class fMain : Form
    {
        private BookProxy book;
        private int currentPage;
        private string highlight = "";

        public fMain()
        {
            InitializeComponent();
            string sample = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "book.txt");
            if (File.Exists(sample))
                SelectBook(sample);
            else
                UpdateStats();
        }

        private void SelectBook(string path)
        {
            book = new BookProxy(path);   // реальна книга ще не завантажена
            currentPage = 0;
            highlight = "";
            rtbPage.Clear();
            lstResults.Items.Clear();
            lbTitle.Text = "Книга: " + book.Title;
            lbPage.Text = "Натисніть «Далі», щоб почати читати";
            UpdateStats();
        }

        private void ShowPage(int number)
        {
            if (book == null) return;

            try
            {
                if (number < 1 || number > book.PageCount) return;

                rtbPage.Text = book.GetPage(number);
                currentPage = number;
                nudPage.Maximum = book.PageCount;
                nudPage.Value = number;
                lbPage.Text = "Сторінка " + number + " із " + book.PageCount;
                HighlightText();
                UpdateStats();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Не вдалося прочитати книгу: " + ex.Message, "Помилка");
            }
        }

        private void HighlightText()
        {
            if (highlight.Length == 0) return;

            foreach (Match match in Regex.Matches(rtbPage.Text, SearchPattern.Create(highlight), RegexOptions.IgnoreCase))
            {
                rtbPage.Select(match.Index, match.Length);
                rtbPage.SelectionBackColor = Color.Yellow;
            }
            rtbPage.Select(0, 0);
        }

        private void UpdateStats()
        {
            bool loaded = book != null && book.IsLoaded;
            lbLoaded.Text = "Книгу завантажено: " + (loaded ? "так" : "ні");
            lbCache.Text = "Сторінок у кеші: " + (book == null ? 0 : book.CachedPages);
            lbHits.Text = "Взято з кешу: " + (book == null ? 0 : book.CacheHits);
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = "Текстові файли|*.txt" })
            {
                if (dialog.ShowDialog() == DialogResult.OK) SelectBook(dialog.FileName);
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            ShowPage(currentPage - 1);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            ShowPage(currentPage + 1);
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            ShowPage((int)nudPage.Value);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (book == null || string.IsNullOrWhiteSpace(tboxSearch.Text))
            {
                MessageBox.Show("Виберіть книгу та введіть слово або фразу.", "Увага");
                return;
            }

            try
            {
                List<int> pages = book.Search(tboxSearch.Text);
                highlight = tboxSearch.Text.Trim();
                lstResults.Items.Clear();
                foreach (int page in pages)
                {
                    lstResults.Items.Add("Сторінка " + page);
                }
                UpdateStats();

                if (pages.Count > 0)
                    lstResults.SelectedIndex = 0;
                else
                    MessageBox.Show("Нічого не знайдено.", "Пошук");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Не вдалося прочитати книгу: " + ex.Message, "Помилка");
            }
        }

        private void lstResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            var item = lstResults.SelectedItem as string;
            if (item != null) ShowPage(int.Parse(item.Split(' ')[1]));
        }
    }
}
