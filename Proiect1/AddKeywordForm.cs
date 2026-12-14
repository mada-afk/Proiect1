using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proiect1
{
    public class AddKeywordForm : Form
    {
        private readonly TextBox txtKeyword = new() { Dock = DockStyle.Fill };

        public string KeywordText { get; private set; } = string.Empty;

        public AddKeywordForm()
        {
            Text = "Adăugare cuvânt-cheie";
            ClientSize = new Size(380, 130);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(12)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            layout.Controls.Add(new Label
            {
                Text = "Cuvânt-cheie:",
                AutoSize = true,
                Anchor = AnchorStyles.Left
            });
            layout.Controls.Add(txtKeyword);

            var btnOk = new Button { Text = "OK", AutoSize = true };
            var btnCancel = new Button
            {
                Text = "Cancel",
                AutoSize = true,
                DialogResult = DialogResult.Cancel
            };

            var buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 0, 12, 8)
            };
            buttonsPanel.Controls.AddRange(new Control[] { btnCancel, btnOk });

            Controls.Add(layout);
            Controls.Add(buttonsPanel);

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            btnOk.Click += BtnOk_Click;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            string value = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(value))
            {
                MessageBox.Show("Introdu un cuvânt-cheie.", "Atenție",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            KeywordText = value;
            DialogResult = DialogResult.OK;
        }
    }
}
