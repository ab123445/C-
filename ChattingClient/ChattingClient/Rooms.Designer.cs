namespace ChattingClient
{
    partial class Rooms
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BtnRoom1 = new Button();
            BtnRoom2 = new Button();
            BtnRoom3 = new Button();
            lblName = new Label();
            SuspendLayout();
            // 
            // BtnRoom1
            // 
            BtnRoom1.Location = new Point(12, 67);
            BtnRoom1.Name = "BtnRoom1";
            BtnRoom1.Size = new Size(181, 53);
            BtnRoom1.TabIndex = 0;
            BtnRoom1.Text = "1번 방";
            BtnRoom1.UseVisualStyleBackColor = true;
            BtnRoom1.Click += BtnRoom1_Click;
            // 
            // BtnRoom2
            // 
            BtnRoom2.Location = new Point(12, 126);
            BtnRoom2.Name = "BtnRoom2";
            BtnRoom2.Size = new Size(181, 57);
            BtnRoom2.TabIndex = 1;
            BtnRoom2.Text = "2번 방";
            BtnRoom2.UseVisualStyleBackColor = true;
            BtnRoom2.Click += BtnRoom2_Click;
            // 
            // BtnRoom3
            // 
            BtnRoom3.Location = new Point(12, 189);
            BtnRoom3.Name = "BtnRoom3";
            BtnRoom3.Size = new Size(181, 64);
            BtnRoom3.TabIndex = 2;
            BtnRoom3.Text = "3번 방";
            BtnRoom3.UseVisualStyleBackColor = true;
            BtnRoom3.Click += BtnRoom3_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("맑은 고딕", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 129);
            lblName.Location = new Point(12, 9);
            lblName.Name = "lblName";
            lblName.Size = new Size(96, 50);
            lblName.TabIndex = 3;
            lblName.Text = "이름";
            // 
            // Rooms
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(205, 265);
            Controls.Add(lblName);
            Controls.Add(BtnRoom3);
            Controls.Add(BtnRoom2);
            Controls.Add(BtnRoom1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Rooms";
            Text = "Rooms";
            Load += Rooms_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnRoom1;
        private Button BtnRoom2;
        private Button BtnRoom3;
        private Label lblName;
    }
}