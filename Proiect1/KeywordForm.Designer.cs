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
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(250, 65);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(97, 27);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Adaugare";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(42, 141);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(423, 264);
            listBox1.TabIndex = 1;
            // 
            // txtBox
            // 
            txtBox.Location = new Point(57, 65);
            txtBox.Name = "txtBox";
            txtBox.Size = new Size(125, 27);
            txtBox.TabIndex = 2;
            // 
            // btnDelet
            // 
            btnDelet.Location = new Point(562, 384);
            btnDelet.Name = "btnDelet";
            btnDelet.Size = new Size(94, 29);
            btnDelet.TabIndex = 3;
            btnDelet.Text = "Stergere";
            btnDelet.UseVisualStyleBackColor = true;
            // 
            // KeywordForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(673, 450);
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
    }
}