using Microsoft.Data.Sqlite;
using Proiect1.Repository;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Proiect1
{
    public partial class KeywordForm : Form
    {
        private readonly List<string> _keywords;

        public KeywordForm(List<string> keywords)
        {
            InitializeComponent();
            _keywords = keywords;

            Text = "Vizualizare / Ștergere cuvinte-cheie";
            StartPosition = FormStartPosition.CenterParent;

            if (txtBox != null) txtBox.Visible = false;
            if (btnAdd != null) btnAdd.Visible = false;

            btnDelet.Click += btnDelet_Click;
            RefreshList();
        }

        private void RefreshList()
        {
            listBox1.Items.Clear();
            foreach (var kw in _keywords)
            {
                listBox1.Items.Add(kw);
            }
        }

        private async void btnDelet_Click(object? sender, EventArgs e)
        {
            if (listBox1.SelectedItem is not string selectedKeyword)
            {
                MessageBox.Show("Selectează un cuvânt-cheie din listă pentru a-l șterge.",
                    "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Sigur dorești să ștergi cuvântul-cheie \"{selectedKeyword}\"?",
                "Confirmare ștergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                if (await KeywordRepository.Instance.DeleteAsync(selectedKeyword))
                {
                    _keywords.Remove(selectedKeyword);
                    RefreshList();
                }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Eroare la ștergerea din baza de date: {ex.Message}",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}