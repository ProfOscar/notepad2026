using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace Notepad
{
    public partial class FormMain : Form
    {
        #region costanti

        const string PROGRAM_NAME_SHORT = "Blocco note";
        const string PROGRAM_NAME_FULL = "Blocco note di Windows";

        #endregion

        #region variabili

        string filePath = "";
        string fileName = "Senza nome";
        string lastSavedContent = string.Empty;
        bool isCancelSave = false;
        bool isCancelOpen = false;

        #endregion

        #region inizializzazioni

        public FormMain()
        {
            InitializeComponent();
            aCapoAutomaticoToolStripMenuItem.CheckOnClick = true;
            barraDiStatoToolStripMenuItem.CheckOnClick = true;
            pageSetupDialog.Document = printDocument;
            printDialog.Document = printDocument;
            rtbMain.WordWrap = false;
            CreateNew();
            EnableDisableButtons();
        }

        #endregion

        #region interazioni_utente

        private void nuovoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rtbMain.Text != lastSavedContent)
            {
                // c'è qualcosa da salvare
                DialogResult rispostaMessageBox = MessageBox.Show(
                        $"Salvare le modifiche a {fileName}?",
                        PROGRAM_NAME_SHORT,
                        MessageBoxButtons.YesNoCancel
                    );
                switch (rispostaMessageBox)
                {
                    case DialogResult.Yes:
                        salvaToolStripMenuItem_Click(sender, e);
                        if (isCancelSave) return;
                        break;
                    case DialogResult.Cancel:
                        return;
                }
            }
            CreateNew();
        }

        private void nuovafinestraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start(Application.ExecutablePath);
        }

        private void apriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rtbMain.Text != lastSavedContent)
            {
                // c'è qualcosa da salvare
                DialogResult rispostaMessageBox = MessageBox.Show(
                        $"Salvare le modifiche a {fileName}?",
                        PROGRAM_NAME_SHORT,
                        MessageBoxButtons.YesNoCancel
                    );
                switch (rispostaMessageBox)
                {
                    case DialogResult.Yes:
                        // salva e poi apri
                        salvaToolStripMenuItem_Click(sender, e);
                        if (isCancelSave) return;
                        break;
                    case DialogResult.Cancel:
                        return;
                }
            }
            // arrivo qui se non c'è niente da salvare
            // o se ha risposto che non vuole salvare
            // o se ha risposto che vuole salvare e poi ha annullato
            openFileDialog.FileName = "";
            DialogResult rispostaDialog = openFileDialog.ShowDialog();
            if (rispostaDialog == DialogResult.OK)
                OpenFile(openFileDialog.FileName, rtbMain);
        }

        private void salvaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (filePath != "")
                SaveFile(filePath, rtbMain.Text);
            else
                salvaconnomeToolStripMenuItem_Click(sender, e);
        }

        private void salvaconnomeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            isCancelSave = false;
            DialogResult rispostaDialog = saveFileDialog.ShowDialog();
            if (rispostaDialog == DialogResult.OK)
                SaveFile(saveFileDialog.FileName, rtbMain.Text);
            else
                isCancelSave = true;
        }

        private void impostaPaginaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pageSetupDialog.ShowDialog();
        }

        private void stampaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            printDocument.DocumentName = fileName;
            if (printDialog.ShowDialog() == DialogResult.OK)
                printDocument.Print();
        }

        private void esciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void annullaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rtbMain.CanRedo)
                rtbMain.Redo();
            else
                rtbMain.Undo();
        }

        private void tagliaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbMain.Cut();
            incollaToolStripMenuItem.Enabled = true;
        }

        private void copiaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbMain.Copy();
            incollaToolStripMenuItem.Enabled = true;
        }

        private void incollaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbMain.Paste();
        }

        private void eliminaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbMain.SelectedText = "";
        }

        private void selezionatuttoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbMain.SelectAll();
        }

        private void oraDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbMain.SelectedText = DateTime.Now.ToString("HH:mm dd/MM/yyyy");
        }

        private void aCapoAutomaticoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbMain.WordWrap = aCapoAutomaticoToolStripMenuItem.Checked;
        }

        private void formatoCarattereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog.Font = rtbMain.Font;
            if (fontDialog.ShowDialog() == DialogResult.OK) 
                rtbMain.Font = fontDialog.Font;
        }

        private void zoomavantiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rtbMain.ZoomFactor < 5)
                rtbMain.ZoomFactor += (float)0.1;
        }

        private void zoomindietroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rtbMain.ZoomFactor >= 0.2)
            rtbMain.ZoomFactor -= 0.1f;
        }

        private void ripristinaZoomPredefinitoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbMain.ZoomFactor = 1;
        }

        private void barraDiStatoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            statusStripBottom.Visible = barraDiStatoToolStripMenuItem.Checked;
        }

        private void guidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("https://go.microsoft.com/fwlink/?LinkId=834783");
        }

        private void inviaFeedbackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("https://github.com/ProfOscar/notepad2026/issues");
        }

        private void informazionisuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox about = new AboutBox();
            about.ShowDialog();
        }

        #endregion

        #region gestori_evento

        private void FormMain_Activated(object sender, EventArgs e)
        {
            incollaToolStripMenuItem.Enabled = Clipboard.ContainsText();
        }

        private void rtbMain_TextChanged(object sender, EventArgs e)
        {
            SetTitle();
            annullaToolStripMenuItem.Enabled = true;
        }

        private void rtbMain_SelectionChanged(object sender, EventArgs e)
        {
            EnableDisableButtons();
        }

        private int indexFirstCharOnPage; // serve solo alle funzioni di stampa
        private void printDocument_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            indexFirstCharOnPage = 0;
        }

        private void printDocument_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            indexFirstCharOnPage = rtbMain.FormatRange(false, e, indexFirstCharOnPage, rtbMain.TextLength);
            e.HasMorePages = indexFirstCharOnPage < rtbMain.TextLength;
        }

        private void printDocument_EndPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            rtbMain.FormatRangeDone();
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (lastSavedContent != rtbMain.Text)
            {
                // c'è qualcosa da salvare
                DialogResult rispostaMessageBox = MessageBox.Show(
                        $"Salvare le modifiche a {fileName}?",
                        PROGRAM_NAME_SHORT,
                        MessageBoxButtons.YesNoCancel
                    );
                switch (rispostaMessageBox)
                {
                    case DialogResult.Yes:
                        salvaToolStripMenuItem_Click(sender, e);
                        if (isCancelSave) e.Cancel = true;
                        break;
                    case DialogResult.Cancel:
                        // annullo la chiusura della form
                        e.Cancel = true;
                        break;
                }

            }
        }

        #endregion

        #region funzioni_custom

        private void SetTitle()
        {
            string prepend = rtbMain.Text != lastSavedContent ? "*" : "";
            Text = $"{prepend}{fileName} - {PROGRAM_NAME_FULL}";
        }

        private void EnableDisableButtons()
        {
            tagliaToolStripMenuItem.Enabled =
                copiaToolStripMenuItem.Enabled =
                eliminaToolStripMenuItem.Enabled =
                rtbMain.SelectionLength > 0;
        }

        private void CreateNew()
        {
            filePath = "";
            fileName = "Senza nome";
            rtbMain.Text = "";
            lastSavedContent = "";
            SetTitle();
            annullaToolStripMenuItem.Enabled = false;
        }

        private void OpenFile(string file, RichTextBox target)
        {
            try
            {
                target.Text = File.ReadAllText(file);
                lastSavedContent = target.Text;
                filePath = file;
                fileName = Path.GetFileName(file);
                SetTitle();
            }
            catch (Exception)
            {
                MessageBox.Show("Apertura non riuscita.",
                    "Apri file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SaveFile(string file, string content)
        {
            try
            {
                File.WriteAllText(file, content);
                filePath = file;
                fileName = Path.GetFileName(file);
                lastSavedContent = content;
                SetTitle();
            }
            catch (Exception)
            {
                MessageBox.Show("Salvataggio non riuscito.",
                    "Salva file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion
    }
}
