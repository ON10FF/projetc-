using SenAgriculture.Views;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SenAgriculture
{
    public partial class frmMDI : Form
    {
        private string _nomUtilisateur;

        public frmMDI(string nomUtilisateur = "Administrateur")
        {
            InitializeComponent();
            _nomUtilisateur = nomUtilisateur;
            StyleForm();
        }

        private void StyleForm()
        {
            this.Text = $"SenAgriculture V2 — {_nomUtilisateur}";
            menuStrip1.BackColor = Color.FromArgb(34, 139, 34);
            menuStrip1.ForeColor = Color.White;
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                item.ForeColor = Color.White;
                item.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }
            statusBar.BackColor = Color.FromArgb(34, 139, 34);
            statusBar.ForeColor = Color.White;
            lblStatut.Text = $"  Connecté : {_nomUtilisateur}   |   {DateTime.Now:dd/MM/yyyy HH:mm}";
        }

        private void OuvrirForm(Form f)
        {
            foreach (Form child in this.MdiChildren) child.Close();
            f.MdiParent = this;
            f.Show();
            f.WindowState = FormWindowState.Maximized;
        }

        private void categorieToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmCategorie());

        private void produitToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmProduit());

        private void clientToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmClient());

        private void stockToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmStock());

        private void commandeToolStripMenuItem_Click(object sender, EventArgs e)
            => OuvrirForm(new frmCommande());

        private void seDeconnecterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmConnexion().Show();
            this.Close();
        }

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
            => Application.Exit();
    }
}
