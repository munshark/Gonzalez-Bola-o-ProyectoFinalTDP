using System;
using System.Windows.Forms;

namespace ProyectoFinalTDP
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FormUsuarios();
            f.MdiParent = this;
            f.Show();
        }

        private void librosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FormLibros();
            f.MdiParent = this;
            f.Show();
        }

        private void prestamosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new FormPrestamos();
            f.MdiParent = this;
            f.Show();
        }
    }
}
