namespace PaintBrush
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            msBar = new MenuStrip();
            tsBar = new ToolStrip();
            tsLeftBar = new ToolStrip();
            cdColor = new ColorDialog();
            편집ToolStripMenuItem = new ToolStripMenuItem();
            새로만들기ToolStripMenuItem = new ToolStripMenuItem();
            끝내기ToolStripMenuItem = new ToolStripMenuItem();
            모양ToolStripMenuItem = new ToolStripMenuItem();
            직선ToolStripMenuItem = new ToolStripMenuItem();
            곡선ToolStripMenuItem = new ToolStripMenuItem();
            원ToolStripMenuItem = new ToolStripMenuItem();
            사각형ToolStripMenuItem = new ToolStripMenuItem();
            편집ToolStripMenuItem1 = new ToolStripMenuItem();
            굵기ToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripMenuItem();
            toolStripMenuItem5 = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripMenuItem();
            색상ToolStripMenuItem = new ToolStripMenuItem();
            색편집ToolStripMenuItem = new ToolStripMenuItem();
            tsbtnRefresh = new ToolStripButton();
            tsbtnBlack = new ToolStripButton();
            msBar.SuspendLayout();
            tsBar.SuspendLayout();
            SuspendLayout();
            // 
            // msBar
            // 
            msBar.Items.AddRange(new ToolStripItem[] { 편집ToolStripMenuItem, 모양ToolStripMenuItem, 편집ToolStripMenuItem1, 색상ToolStripMenuItem });
            msBar.Location = new Point(0, 0);
            msBar.Name = "msBar";
            msBar.RenderMode = ToolStripRenderMode.System;
            msBar.Size = new Size(484, 24);
            msBar.TabIndex = 0;
            msBar.Text = "menuStrip1";
            // 
            // tsBar
            // 
            tsBar.Items.AddRange(new ToolStripItem[] { tsbtnRefresh, tsbtnBlack });
            tsBar.Location = new Point(0, 24);
            tsBar.Name = "tsBar";
            tsBar.RenderMode = ToolStripRenderMode.System;
            tsBar.Size = new Size(484, 25);
            tsBar.TabIndex = 1;
            tsBar.Text = "toolStrip1";
            // 
            // tsLeftBar
            // 
            tsLeftBar.Dock = DockStyle.Left;
            tsLeftBar.Location = new Point(0, 49);
            tsLeftBar.Name = "tsLeftBar";
            tsLeftBar.RenderMode = ToolStripRenderMode.System;
            tsLeftBar.Size = new Size(26, 412);
            tsLeftBar.TabIndex = 2;
            tsLeftBar.Text = "toolStrip2";
            // 
            // 편집ToolStripMenuItem
            // 
            편집ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 새로만들기ToolStripMenuItem, 끝내기ToolStripMenuItem });
            편집ToolStripMenuItem.Name = "편집ToolStripMenuItem";
            편집ToolStripMenuItem.Size = new Size(43, 20);
            편집ToolStripMenuItem.Text = "편집";
            // 
            // 새로만들기ToolStripMenuItem
            // 
            새로만들기ToolStripMenuItem.Name = "새로만들기ToolStripMenuItem";
            새로만들기ToolStripMenuItem.Size = new Size(180, 22);
            새로만들기ToolStripMenuItem.Text = "새로 만들기";
            // 
            // 끝내기ToolStripMenuItem
            // 
            끝내기ToolStripMenuItem.Name = "끝내기ToolStripMenuItem";
            끝내기ToolStripMenuItem.Size = new Size(180, 22);
            끝내기ToolStripMenuItem.Text = "끝내기";
            // 
            // 모양ToolStripMenuItem
            // 
            모양ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 직선ToolStripMenuItem, 곡선ToolStripMenuItem, 원ToolStripMenuItem, 사각형ToolStripMenuItem });
            모양ToolStripMenuItem.Name = "모양ToolStripMenuItem";
            모양ToolStripMenuItem.Size = new Size(43, 20);
            모양ToolStripMenuItem.Text = "모양";
            // 
            // 직선ToolStripMenuItem
            // 
            직선ToolStripMenuItem.Name = "직선ToolStripMenuItem";
            직선ToolStripMenuItem.Size = new Size(180, 22);
            직선ToolStripMenuItem.Text = "직선";
            // 
            // 곡선ToolStripMenuItem
            // 
            곡선ToolStripMenuItem.Name = "곡선ToolStripMenuItem";
            곡선ToolStripMenuItem.Size = new Size(180, 22);
            곡선ToolStripMenuItem.Text = "곡선";
            // 
            // 원ToolStripMenuItem
            // 
            원ToolStripMenuItem.Name = "원ToolStripMenuItem";
            원ToolStripMenuItem.Size = new Size(180, 22);
            원ToolStripMenuItem.Text = "원";
            // 
            // 사각형ToolStripMenuItem
            // 
            사각형ToolStripMenuItem.Name = "사각형ToolStripMenuItem";
            사각형ToolStripMenuItem.Size = new Size(180, 22);
            사각형ToolStripMenuItem.Text = "사각형";
            // 
            // 편집ToolStripMenuItem1
            // 
            편집ToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { 굵기ToolStripMenuItem });
            편집ToolStripMenuItem1.Name = "편집ToolStripMenuItem1";
            편집ToolStripMenuItem1.Size = new Size(43, 20);
            편집ToolStripMenuItem1.Text = "편집";
            // 
            // 굵기ToolStripMenuItem
            // 
            굵기ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem2, toolStripMenuItem3, toolStripMenuItem4, toolStripMenuItem5, toolStripMenuItem6 });
            굵기ToolStripMenuItem.Name = "굵기ToolStripMenuItem";
            굵기ToolStripMenuItem.Size = new Size(180, 22);
            굵기ToolStripMenuItem.Text = "굵기";
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(180, 22);
            toolStripMenuItem2.Text = "1";
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(180, 22);
            toolStripMenuItem3.Text = "2";
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(180, 22);
            toolStripMenuItem4.Text = "3";
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(180, 22);
            toolStripMenuItem5.Text = "4";
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(180, 22);
            toolStripMenuItem6.Text = "5";
            // 
            // 색상ToolStripMenuItem
            // 
            색상ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 색편집ToolStripMenuItem });
            색상ToolStripMenuItem.Name = "색상ToolStripMenuItem";
            색상ToolStripMenuItem.Size = new Size(43, 20);
            색상ToolStripMenuItem.Text = "색상";
            // 
            // 색편집ToolStripMenuItem
            // 
            색편집ToolStripMenuItem.Name = "색편집ToolStripMenuItem";
            색편집ToolStripMenuItem.Size = new Size(180, 22);
            색편집ToolStripMenuItem.Text = "색 편집";
            // 
            // tsbtnRefresh
            // 
            tsbtnRefresh.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbtnRefresh.Image = (Image)resources.GetObject("tsbtnRefresh.Image");
            tsbtnRefresh.ImageTransparentColor = Color.Magenta;
            tsbtnRefresh.Name = "tsbtnRefresh";
            tsbtnRefresh.Size = new Size(23, 22);
            tsbtnRefresh.Text = "새로고침";
            // 
            // tsbtnBlack
            // 
            tsbtnBlack.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbtnBlack.Image = (Image)resources.GetObject("tsbtnBlack.Image");
            tsbtnBlack.ImageTransparentColor = Color.Magenta;
            tsbtnBlack.Name = "tsbtnBlack";
            tsbtnBlack.Size = new Size(23, 22);
            tsbtnBlack.Text = "검정색";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(484, 461);
            Controls.Add(tsLeftBar);
            Controls.Add(tsBar);
            Controls.Add(msBar);
            MainMenuStrip = msBar;
            Name = "Form1";
            Text = "그림판";
            msBar.ResumeLayout(false);
            msBar.PerformLayout();
            tsBar.ResumeLayout(false);
            tsBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip msBar;
        private ToolStrip tsBar;
        private ToolStrip tsLeftBar;
        private ColorDialog cdColor;
        private ToolStripMenuItem 편집ToolStripMenuItem;
        private ToolStripMenuItem 새로만들기ToolStripMenuItem;
        private ToolStripMenuItem 끝내기ToolStripMenuItem;
        private ToolStripMenuItem 모양ToolStripMenuItem;
        private ToolStripMenuItem 직선ToolStripMenuItem;
        private ToolStripMenuItem 곡선ToolStripMenuItem;
        private ToolStripMenuItem 원ToolStripMenuItem;
        private ToolStripMenuItem 사각형ToolStripMenuItem;
        private ToolStripMenuItem 편집ToolStripMenuItem1;
        private ToolStripMenuItem 굵기ToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem toolStripMenuItem5;
        private ToolStripMenuItem toolStripMenuItem6;
        private ToolStripMenuItem 색상ToolStripMenuItem;
        private ToolStripMenuItem 색편집ToolStripMenuItem;
        private ToolStripButton tsbtnRefresh;
        private ToolStripButton tsbtnBlack;
    }
}
