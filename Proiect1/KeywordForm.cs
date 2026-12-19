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
            btnExport.Click += btnExport_Click;
            btnImport.Click += btnImport_Click;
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

        private async void btnExport_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Exportă cuvintele-cheie în CSV",
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FileName = "keywords.csv"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var lines = new List<string> { "Keyword" };
                lines.AddRange(_keywords);

                await File.WriteAllLinesAsync(sfd.FileName, lines);

                MessageBox.Show($"Au fost exportate {_keywords.Count} cuvinte-cheie.",
                    "Export reușit", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Eroare la scrierea fișierului: {ex.Message}",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnImport_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Importă cuvinte-cheie din CSV",
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                string[] lines = await File.ReadAllLinesAsync(ofd.FileName);
                int addedCount = 0;
                int skippedCount = 0;

                foreach (string rawLine in lines)
                {
                    string word = rawLine.Trim();

                    // Ignorăm liniile goale și header-ul CSV ("Keyword")
                    if (string.IsNullOrEmpty(word) ||
                        string.Equals(word, "Keyword", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // Păstrăm validarea de lungime maximă (64 caractere)
                    if (word.Length > 64)
                    {
                        skippedCount++;
                        continue;
                    }

                    bool added = await KeywordRepository.Instance.AddAsync(word);
                    if (added)
                    {
                        _keywords.Add(word);
                        addedCount++;
                    }
                    else
                    {
                        skippedCount++;
                    }
                }

                RefreshList();

                MessageBox.Show(
                    $"Import finalizat:\n- {addedCount} cuvinte noi adăugate\n- {skippedCount} ignorate (duplicate sau invalide)",
                    "Import CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Eroare la citirea fișierului: {ex.Message}",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Eroare la baza de date în timpul importului: {ex.Message}",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}