namespace Proiect1
{
    partial class KeywordForm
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
            btnAdd = new Button();
            listBox1 = new ListBox();
            txtBox = new TextBox();
            btnDelet = new Button();
            btnExport = new Button();
            btnImport = new Button();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Coral;
            btnAdd.Location = new Point(541, 13);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(97, 27);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Adaugare";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // listBox1
            // 
            listBox1.BackColor = Color.Aquamarine;
            listBox1.ForeColor = Color.Black;
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 23);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(518, 404);
            listBox1.Sorted = true;
            listBox1.TabIndex = 1;
            // 
            // txtBox
            // 
            txtBox.Location = new Point(536, 46);
            txtBox.Name = "txtBox";
            txtBox.Size = new Size(125, 27);
            txtBox.TabIndex = 2;
            // 
            // btnDelet
            // 
            btnDelet.BackColor = Color.Salmon;
            btnDelet.Location = new Point(541, 391);
            btnDelet.Name = "btnDelet";
            btnDelet.Size = new Size(120, 47);
            btnDelet.TabIndex = 3;
            btnDelet.Text = "Stergere";
            btnDelet.UseVisualStyleBackColor = false;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.CornflowerBlue;
            btnExport.Location = new Point(544, 323);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(117, 47);
            btnExport.TabIndex = 4;
            btnExport.Text = "Export CSV";
            btnExport.UseVisualStyleBackColor = false;
            // 
            // btnImport
            // 
            btnImport.BackColor = Color.DarkKhaki;
            btnImport.Location = new Point(544, 255);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(117, 47);
            btnImport.TabIndex = 5;
            btnImport.Text = "Import CSV";
            btnImport.UseVisualStyleBackColor = false;
            // 
            // KeywordForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(673, 450);
            Controls.Add(btnImport);
            Controls.Add(btnExport);
            Controls.Add(btnDelet);
            Controls.Add(txtBox);
            Controls.Add(listBox1);
            Controls.Add(btnAdd);
            Name = "KeywordForm";
            Text = "KeywordForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private ListBox listBox1;
        private TextBox txtBox;
        private Button btnDelet;
        private Button btnExport;
        private Button btnImport;
    }
}