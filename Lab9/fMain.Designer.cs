namespace Lab9
{
    partial class fMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lbTitle = new System.Windows.Forms.Label();
            this.btnOpen = new System.Windows.Forms.Button();
            this.rtbPage = new System.Windows.Forms.RichTextBox();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.lbPage = new System.Windows.Forms.Label();
            this.nudPage = new System.Windows.Forms.NumericUpDown();
            this.btnGo = new System.Windows.Forms.Button();
            this.lbSearch = new System.Windows.Forms.Label();
            this.tboxSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lstResults = new System.Windows.Forms.ListBox();
            this.lbLoaded = new System.Windows.Forms.Label();
            this.lbCache = new System.Windows.Forms.Label();
            this.lbHits = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lbTitle.Location = new System.Drawing.Point(20, 23);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(450, 22);
            this.lbTitle.TabIndex = 0;
            this.btnOpen.Location = new System.Drawing.Point(480, 17);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(150, 32);
            this.btnOpen.TabIndex = 1;
            this.btnOpen.Text = "Відкрити книгу";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            this.rtbPage.Location = new System.Drawing.Point(20, 60);
            this.rtbPage.Name = "rtbPage";
            this.rtbPage.Size = new System.Drawing.Size(610, 340);
            this.rtbPage.TabIndex = 2;
            this.rtbPage.ReadOnly = true;
            this.rtbPage.BackColor = System.Drawing.Color.White;
            this.rtbPage.Font = new System.Drawing.Font("Georgia", 11F);
            this.btnPrev.Location = new System.Drawing.Point(20, 412);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(110, 32);
            this.btnPrev.TabIndex = 3;
            this.btnPrev.Text = "Назад";
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            this.btnNext.Location = new System.Drawing.Point(140, 412);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(110, 32);
            this.btnNext.TabIndex = 4;
            this.btnNext.Text = "Далі";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            this.lbPage.Location = new System.Drawing.Point(265, 418);
            this.lbPage.Name = "lbPage";
            this.lbPage.Size = new System.Drawing.Size(170, 22);
            this.lbPage.TabIndex = 5;
            this.nudPage.Location = new System.Drawing.Point(440, 416);
            this.nudPage.Name = "nudPage";
            this.nudPage.Size = new System.Drawing.Size(80, 26);
            this.nudPage.TabIndex = 6;
            this.nudPage.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudPage.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudPage.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.btnGo.Location = new System.Drawing.Point(530, 412);
            this.btnGo.Name = "btnGo";
            this.btnGo.Size = new System.Drawing.Size(100, 32);
            this.btnGo.TabIndex = 7;
            this.btnGo.Text = "Перейти";
            this.btnGo.UseVisualStyleBackColor = true;
            this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
            this.lbSearch.Location = new System.Drawing.Point(650, 23);
            this.lbSearch.Name = "lbSearch";
            this.lbSearch.Size = new System.Drawing.Size(230, 22);
            this.lbSearch.TabIndex = 8;
            this.lbSearch.Text = "Слово або фраза:";
            this.tboxSearch.Location = new System.Drawing.Point(650, 60);
            this.tboxSearch.Name = "tboxSearch";
            this.tboxSearch.Size = new System.Drawing.Size(230, 26);
            this.tboxSearch.TabIndex = 9;
            this.btnSearch.Location = new System.Drawing.Point(650, 95);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(230, 32);
            this.btnSearch.TabIndex = 10;
            this.btnSearch.Text = "Знайти";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.lstResults.Location = new System.Drawing.Point(650, 140);
            this.lstResults.Name = "lstResults";
            this.lstResults.Size = new System.Drawing.Size(230, 200);
            this.lstResults.TabIndex = 11;
            this.lstResults.SelectedIndexChanged += new System.EventHandler(this.lstResults_SelectedIndexChanged);
            this.lbLoaded.Location = new System.Drawing.Point(650, 360);
            this.lbLoaded.Name = "lbLoaded";
            this.lbLoaded.Size = new System.Drawing.Size(230, 22);
            this.lbLoaded.TabIndex = 12;
            this.lbCache.Location = new System.Drawing.Point(650, 388);
            this.lbCache.Name = "lbCache";
            this.lbCache.Size = new System.Drawing.Size(230, 22);
            this.lbCache.TabIndex = 13;
            this.lbHits.Location = new System.Drawing.Point(650, 416);
            this.lbHits.Name = "lbHits";
            this.lbHits.Size = new System.Drawing.Size(230, 22);
            this.lbHits.TabIndex = 14;
            this.AcceptButton = this.btnSearch;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 460);
            this.Controls.Add(this.lbTitle);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.rtbPage);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.lbPage);
            this.Controls.Add(this.nudPage);
            this.Controls.Add(this.btnGo);
            this.Controls.Add(this.lbSearch);
            this.Controls.Add(this.tboxSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lstResults);
            this.Controls.Add(this.lbLoaded);
            this.Controls.Add(this.lbCache);
            this.Controls.Add(this.lbHits);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "fMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Електронна книга (Proxy)";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lbTitle;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.RichTextBox rtbPage;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lbPage;
        private System.Windows.Forms.NumericUpDown nudPage;
        private System.Windows.Forms.Button btnGo;
        private System.Windows.Forms.Label lbSearch;
        private System.Windows.Forms.TextBox tboxSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ListBox lstResults;
        private System.Windows.Forms.Label lbLoaded;
        private System.Windows.Forms.Label lbCache;
        private System.Windows.Forms.Label lbHits;
    }
}
