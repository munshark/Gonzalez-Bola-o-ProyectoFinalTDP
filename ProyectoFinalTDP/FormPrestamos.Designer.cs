namespace ProyectoFinalTDP
{
    partial class FormPrestamos
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblUsuario; private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblLibro; private System.Windows.Forms.TextBox txtLibro;
        private System.Windows.Forms.Label lblFecha; private System.Windows.Forms.TextBox txtFecha;
        private System.Windows.Forms.Label lblEstado; private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridView dgv;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(12, 15);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Text = "Usuario:";

            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtUsuario.Location = new System.Drawing.Point(120, 12);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(220, 23);


            this.lblLibro = new System.Windows.Forms.Label();
            this.lblLibro.AutoSize = true;
            this.lblLibro.Location = new System.Drawing.Point(12, 45);
            this.lblLibro.Name = "lblLibro";
            this.lblLibro.Text = "Libro:";

            this.txtLibro = new System.Windows.Forms.TextBox();
            this.txtLibro.Location = new System.Drawing.Point(120, 42);
            this.txtLibro.Name = "txtLibro";
            this.txtLibro.Size = new System.Drawing.Size(220, 23);


            this.lblFecha = new System.Windows.Forms.Label();
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(12, 75);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Text = "Fecha:";

            this.txtFecha = new System.Windows.Forms.TextBox();
            this.txtFecha.Location = new System.Drawing.Point(120, 72);
            this.txtFecha.Name = "txtFecha";
            this.txtFecha.Size = new System.Drawing.Size(220, 23);


            this.lblEstado = new System.Windows.Forms.Label();
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(12, 105);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Text = "Estado:";

            this.txtEstado = new System.Windows.Forms.TextBox();
            this.txtEstado.Location = new System.Drawing.Point(120, 102);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.Size = new System.Drawing.Size(220, 23);


            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // btnGuardar
            this.btnGuardar.Location = new System.Drawing.Point(360, 15);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(80, 25);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // btnModificar
            this.btnModificar.Location = new System.Drawing.Point(360, 50);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(80, 25);
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // btnEliminar
            this.btnEliminar.Location = new System.Drawing.Point(360, 85);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(80, 25);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // dgv
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(12, 145);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(700, 250);
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Columns.Clear();
            this.dgv.Columns.Add("Usuario", "Usuario");
            this.dgv.Columns.Add("Libro", "Libro");
            this.dgv.Columns.Add("Fecha", "Fecha");
            this.dgv.Columns.Add("Estado", "Estado");
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.txtUsuario);

            this.Controls.Add(this.lblLibro);
            this.Controls.Add(this.txtLibro);

            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.txtFecha);

            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.txtEstado);

            // 
            // FormPrestamos
            // 
            this.ClientSize = new System.Drawing.Size(740, 415);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.dgv);
            this.Name = "FormPrestamos";
            this.Text = "FormPrestamos";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}