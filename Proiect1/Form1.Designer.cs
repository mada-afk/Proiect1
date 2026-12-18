namespace Proiect1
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
            webBrowser = new Microsoft.Web.WebView2.WinForms.WebView2();
            tsMenu = new ToolStrip();
            txtUrl = new ToolStripTextBox();
            btnGo = new ToolStripButton();
            btnBack = new ToolStripButton();
            btnForward = new ToolStripButton();
            btnHome = new ToolStripButton();
            menuStrip1 = new MenuStrip();
            menuKeyWord = new ToolStripMenuItem();
            menuViewDelete = new ToolStripMenuItem();
            menuAdd = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)webBrowser).BeginInit();
            tsMenu.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // webBrowser
            // 
            webBrowser.AllowExternalDrop = true;
            webBrowser.BackColor = Color.GhostWhite;
            webBrowser.CreationProperties = null;
            webBrowser.DefaultBackgroundColor = Color.Aquamarine;
            webBrowser.Dock = DockStyle.Fill;
            webBrowser.Location = new Point(0, 0);
            webBrowser.Name = "webBrowser";
            webBrowser.Size = new Size(874, 626);
            webBrowser.TabIndex = 0;
            webBrowser.ZoomFactor = 1D;
            webBrowser.NavigationStarting += webBrowser_NavigationStarting;
            // 
            // tsMenu
            // 
            tsMenu.BackColor = Color.Bisque;
            tsMenu.ImageScalingSize = new Size(20, 20);
            tsMenu.Items.AddRange(new ToolStripItem[] { txtUrl, btnGo, btnBack, btnForward, btnHome });
            tsMenu.Location = new Point(0, 28);
            tsMenu.Name = "tsMenu";
            tsMenu.Size = new Size(874, 27);
            tsMenu.TabIndex = 1;
            tsMenu.Text = "toolStrip1";
            // 
            // txtUrl
            // 
            txtUrl.BackColor = Color.Goldenrod;
            txtUrl.BorderStyle = BorderStyle.None;
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(300, 27);
            // 
            // btnGo
            // 
            btnGo.BackColor = Color.DarkSalmon;
            btnGo.ForeColor = SystemColors.ControlText;
            btnGo.Image = (Image)resources.GetObject("btnGo.Image");
            btnGo.ImageTransparentColor = Color.Magenta;
            btnGo.Name = "btnGo";
            btnGo.Size = new Size(52, 24);
            btnGo.Text = "Go";
            btnGo.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnGo.Click += btnGo_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkCyan;
            btnBack.Image = (Image)resources.GetObject("btnBack.Image");
            btnBack.ImageTransparentColor = Color.Magenta;
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(64, 24);
            btnBack.Text = "Back";
            btnBack.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnBack.Click += btnBack_Click;
            // 
            // btnForward
            // 
            btnForward.BackColor = Color.Gold;
            btnForward.Image = (Image)resources.GetObject("btnForward.Image");
            btnForward.ImageTransparentColor = Color.Magenta;
            btnForward.Name = "btnForward";
            btnForward.Size = new Size(87, 24);
            btnForward.Text = "Forward";
            btnForward.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnForward.Click += btnForward_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.DarkOrange;
            btnHome.Image = (Image)resources.GetObject("btnHome.Image");
            btnHome.ImageTransparentColor = Color.Magenta;
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(74, 24);
            btnHome.Text = "Home";
            btnHome.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnHome.Click += btnHome_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Bisque;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuKeyWord });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(874, 28);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuKeyWord
            // 
            menuKeyWord.BackColor = SystemColors.Control;
            menuKeyWord.DropDownItems.AddRange(new ToolStripItem[] { menuViewDelete, menuAdd });
            menuKeyWord.ForeColor = Color.Crimson;
            menuKeyWord.Name = "menuKeyWord";
            menuKeyWord.Size = new Size(113, 24);
            menuKeyWord.Text = "Cuvinte-cheie";
            // 
            // menuViewDelete
            // 
            menuViewDelete.DisplayStyle = ToolStripItemDisplayStyle.Text;
            menuViewDelete.ForeColor = Color.Crimson;
            menuViewDelete.Name = "menuViewDelete";
            menuViewDelete.Size = new Size(234, 26);
            menuViewDelete.Text = "Vizualizare / Ștergere";
            menuViewDelete.Click += menuViewDelete_Click;
            // 
            // menuAdd
            // 
            menuAdd.DisplayStyle = ToolStripItemDisplayStyle.Text;
            menuAdd.ForeColor = Color.Crimson;
            menuAdd.Name = "menuAdd";
            menuAdd.Size = new Size(234, 26);
            menuAdd.Text = "Adăugare";
            menuAdd.Click += menuAdd_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(874, 626);
            Controls.Add(tsMenu);
            Controls.Add(menuStrip1);
            Controls.Add(webBrowser);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)webBrowser).EndInit();
            tsMenu.ResumeLayout(false);
            tsMenu.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webBrowser;
        private ToolStrip tsMenu;
        private ToolStripTextBox txtUrl;
        private ToolStripButton btnGo;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuKeyWord;
        private ToolStripButton btnBack;
        private ToolStripButton btnForward;
        private ToolStripButton btnHome;
        private ToolStripMenuItem menuViewDelete;
        private ToolStripMenuItem menuAdd;
    }
}
