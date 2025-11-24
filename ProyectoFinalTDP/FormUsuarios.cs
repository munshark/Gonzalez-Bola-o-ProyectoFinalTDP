using System;
using System.IO;
using System.Windows.Forms;

namespace ProyectoFinalTDP
{
    public partial class FormUsuarios : Form
    {
        public FormUsuarios()
        {
            InitializeComponent();
            LoadDataToGrid();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "usuarios.txt");
                string line = txtNombre.Text + "|" + txtApellido.Text + "|" + txtRut.Text + "|" + txtTelefono.Text + "|" + txtCorreo.Text;
                File.AppendAllText(path, line + Environment.NewLine);
                LoadDataToGrid();
                MessageBox.Show("Guardado correctamente.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void LoadDataToGrid()
        {
            try
            {
                dgv.Rows.Clear();
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "usuarios.txt");
                if (!File.Exists(path)) return;
                var lines = File.ReadAllLines(path);
                foreach (var l in lines)
                {
                    if (string.IsNullOrWhiteSpace(l)) continue;
                    var parts = l.Split('|');
                    dgv.Rows.Add(parts);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer archivo: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            int idx = dgv.SelectedRows[0].Index;
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "usuarios.txt");
            var lines = new System.Collections.Generic.List<string>(File.Exists(path) ? File.ReadAllLines(path) : new string[0]);
            if (idx >= 0 && idx < lines.Count)
            {
                lines.RemoveAt(idx);
                File.WriteAllLines(path, lines.ToArray());
                LoadDataToGrid();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            int idx = dgv.SelectedRows[0].Index;
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "usuarios.txt");
            var lines = new System.Collections.Generic.List<string>(File.Exists(path) ? File.ReadAllLines(path) : new string[0]);
            string newline = txtNombre.Text + "|" + txtApellido.Text + "|" + txtRut.Text + "|" + txtTelefono.Text + "|" + txtCorreo.Text;
            if (idx >= 0 && idx < lines.Count)
            {
                lines[idx] = newline;
                File.WriteAllLines(path, lines.ToArray());
                LoadDataToGrid();
            }
        }
    }
}