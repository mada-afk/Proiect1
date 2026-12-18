using Microsoft.Data.Sqlite;
using Microsoft.Web.WebView2.Core;
using Proiect1.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Proiect1
{
    public partial class Form1 : Form
    {
        private const string HomeUrl = "https://umfst.ro";
        private List<string> keywords = new();

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await webBrowser.EnsureCoreWebView2Async();

            try
            {
                await KeywordRepository.Instance.InitializeAsync();
                keywords = await KeywordRepository.Instance.GetAllAsync();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show($"Baza de date nu poate fi deschisă: {ex.Message}",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            webBrowser.CoreWebView2.Navigate(HomeUrl);
        }

        private void NavigateToInputUrl()
        {
            string url = txtUrl.Text.Trim();
            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Te rog introdu o adresă web.", "Atenție",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }

            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? validatedUri) ||
                (validatedUri.Scheme != Uri.UriSchemeHttp && validatedUri.Scheme != Uri.UriSchemeHttps))
            {
                MessageBox.Show("Adresa introdusă nu este validă.", "Eroare",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtUrl.Text = validatedUri.ToString();
            webBrowser.CoreWebView2.Navigate(validatedUri.ToString());
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            NavigateToInputUrl();
        }

        private void txtUrl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                NavigateToInputUrl();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (webBrowser.CoreWebView2 != null && webBrowser.CoreWebView2.CanGoBack)
            {
                webBrowser.CoreWebView2.GoBack();
            }
        }

        private void btnForward_Click(object sender, EventArgs e)
        {
            if (webBrowser.CoreWebView2 != null && webBrowser.CoreWebView2.CanGoForward)
            {
                webBrowser.CoreWebView2.GoForward();
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            if (webBrowser.CoreWebView2 != null)
            {
                webBrowser.CoreWebView2.Navigate(HomeUrl);
            }
        }

        private void webBrowser_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (webBrowser.CoreWebView2 != null)
            {
                btnBack.Enabled = webBrowser.CoreWebView2.CanGoBack;
                btnForward.Enabled = webBrowser.CoreWebView2.CanGoForward;
                txtUrl.Text = webBrowser.CoreWebView2.Source;
            }
        }

        private void webBrowser_NavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            string url = e.Uri ?? string.Empty;

            foreach (var keyword in keywords)
            {
                if (url.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    e.Cancel = true;
                    MessageBox.Show($"Accesul la acest site este restricționat! Cuvant cheie: {keyword}",
                        "Pagina blocata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                }
            }
        }

        private void menuViewDelete_Click(object? sender, EventArgs e)
        {
            using var viewForm = new KeywordForm(keywords);
            viewForm.ShowDialog(this);
        }

        private async void menuAdd_Click(object sender, EventArgs e)
        {
            using var addForm = new AddKeywordForm();
            if (addForm.ShowDialog(this) == DialogResult.OK)
            {
                string newKeyword = addForm.KeywordText.Trim();

                try
                {
                    bool added = await KeywordRepository.Instance.AddAsync(newKeyword);
                    if (!added)
                    {
                        MessageBox.Show($"Cuvântul-cheie \"{newKeyword}\" este deja adăugat!",
                            "Duplicat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    keywords.Add(newKeyword);
                    MessageBox.Show($"Cuvântul-cheie \"{newKeyword}\" a fost adăugat.",
                        "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqliteException ex)
                {
                    MessageBox.Show($"Eroare la salvare în baza de date: {ex.Message}",
                        "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}