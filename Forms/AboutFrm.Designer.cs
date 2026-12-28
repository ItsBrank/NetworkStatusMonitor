namespace NetworkStatusMonitor
{
    partial class AboutFrm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutFrm));
            ArchetypeTitleLbl = new Label();
            VersionTitleLbl = new Label();
            RepoTitleLbl = new Label();
            IconsTitleLbl = new Label();
            ArchetypeLbl = new Label();
            VersionLbl = new Label();
            RepoLbl = new Label();
            IconsLbl = new Label();
            SuspendLayout();
            // 
            // ArchetypeTitleLbl
            // 
            ArchetypeTitleLbl.BackColor = Color.Transparent;
            ArchetypeTitleLbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ArchetypeTitleLbl.Location = new Point(12, 9);
            ArchetypeTitleLbl.Name = "ArchetypeTitleLbl";
            ArchetypeTitleLbl.Size = new Size(85, 30);
            ArchetypeTitleLbl.TabIndex = 0;
            ArchetypeTitleLbl.Text = "Archetype:";
            ArchetypeTitleLbl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // VersionTitleLbl
            // 
            VersionTitleLbl.BackColor = Color.Transparent;
            VersionTitleLbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            VersionTitleLbl.Location = new Point(12, 39);
            VersionTitleLbl.Name = "VersionTitleLbl";
            VersionTitleLbl.Size = new Size(85, 30);
            VersionTitleLbl.TabIndex = 1;
            VersionTitleLbl.Text = "Version:";
            VersionTitleLbl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // RepoTitleLbl
            // 
            RepoTitleLbl.BackColor = Color.Transparent;
            RepoTitleLbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RepoTitleLbl.Location = new Point(12, 69);
            RepoTitleLbl.Name = "RepoTitleLbl";
            RepoTitleLbl.Size = new Size(85, 30);
            RepoTitleLbl.TabIndex = 2;
            RepoTitleLbl.Text = "Repo:";
            RepoTitleLbl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // IconsTitleLbl
            // 
            IconsTitleLbl.BackColor = Color.Transparent;
            IconsTitleLbl.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            IconsTitleLbl.Location = new Point(12, 99);
            IconsTitleLbl.Name = "IconsTitleLbl";
            IconsTitleLbl.Size = new Size(85, 30);
            IconsTitleLbl.TabIndex = 3;
            IconsTitleLbl.Text = "Icons:";
            IconsTitleLbl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ArchetypeLbl
            // 
            ArchetypeLbl.BackColor = Color.Transparent;
            ArchetypeLbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ArchetypeLbl.Location = new Point(103, 9);
            ArchetypeLbl.Name = "ArchetypeLbl";
            ArchetypeLbl.Size = new Size(265, 30);
            ArchetypeLbl.TabIndex = 4;
            ArchetypeLbl.Text = "x0";
            ArchetypeLbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // VersionLbl
            // 
            VersionLbl.BackColor = Color.Transparent;
            VersionLbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            VersionLbl.Location = new Point(103, 39);
            VersionLbl.Name = "VersionLbl";
            VersionLbl.Size = new Size(265, 30);
            VersionLbl.TabIndex = 5;
            VersionLbl.Text = "v0.0";
            VersionLbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // RepoLbl
            // 
            RepoLbl.BackColor = Color.Transparent;
            RepoLbl.Cursor = Cursors.Hand;
            RepoLbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Underline, GraphicsUnit.Point, 0);
            RepoLbl.ForeColor = Color.DodgerBlue;
            RepoLbl.Location = new Point(103, 69);
            RepoLbl.Name = "RepoLbl";
            RepoLbl.Size = new Size(265, 30);
            RepoLbl.TabIndex = 6;
            RepoLbl.Text = "Loading...";
            RepoLbl.TextAlign = ContentAlignment.MiddleLeft;
            RepoLbl.Click += RepoLbl_Click;
            // 
            // IconsLbl
            // 
            IconsLbl.BackColor = Color.Transparent;
            IconsLbl.Cursor = Cursors.Hand;
            IconsLbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Underline, GraphicsUnit.Point, 0);
            IconsLbl.ForeColor = Color.DodgerBlue;
            IconsLbl.Location = new Point(103, 99);
            IconsLbl.Name = "IconsLbl";
            IconsLbl.Size = new Size(265, 30);
            IconsLbl.TabIndex = 7;
            IconsLbl.Text = "Loading...";
            IconsLbl.TextAlign = ContentAlignment.MiddleLeft;
            IconsLbl.Click += IconsLbl_Click;
            // 
            // AboutFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 141);
            Controls.Add(IconsLbl);
            Controls.Add(RepoLbl);
            Controls.Add(VersionLbl);
            Controls.Add(ArchetypeLbl);
            Controls.Add(IconsTitleLbl);
            Controls.Add(RepoTitleLbl);
            Controls.Add(VersionTitleLbl);
            Controls.Add(ArchetypeTitleLbl);
            ForeColor = Color.Black;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AboutFrm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ItsBrank's Network Status Monitor | About";
            TopMost = true;
            Load += AboutFrm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label ArchetypeTitleLbl;
        private Label VersionTitleLbl;
        private Label RepoTitleLbl;
        private Label IconsTitleLbl;
        private Label ArchetypeLbl;
        private Label VersionLbl;
        private Label RepoLbl;
        private Label IconsLbl;
    }
}