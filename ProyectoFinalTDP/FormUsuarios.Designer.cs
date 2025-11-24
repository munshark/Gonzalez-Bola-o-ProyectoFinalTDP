namespace ProyectoFinalTDP
{
    partial class FormUsuarios
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblNombre; private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblApellido; private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.Label lblRut; private System.Windows.Forms.TextBox txtRut;
        private System.Windows.Forms.Label lblTelefono; private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblCorreo; private System.Windows.Forms.TextBox txtCorreo;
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
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(12, 15);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Text = "Nombre:";

            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtNombre.Location = new System.Drawing.Point(120, 12);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(220, 23);


            this.lblApellido = new System.Windows.Forms.Label();
            this.lblApellido.AutoSize = true;
            this.lblApellido.Location = new System.Drawing.Point(12, 45);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Text = "Apellido:";

            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtApellido.Location = new System.Drawing.Point(120, 42);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(220, 23);


            this.lblRut = new System.Windows.Forms.Label();
            this.lblRut.AutoSize = true;
            this.lblRut.Location = new System.Drawing.Point(12, 75);
            this.lblRut.Name = "lblRut";
            this.lblRut.Text = "Rut:";

            this.txtRut = new System.Windows.Forms.TextBox();
            this.txtRut.Location = new System.Drawing.Point(120, 72);
            this.txtRut.Name = "txtRut";
            this.txtRut.Size = new System.Drawing.Size(220, 23);


            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(12, 105);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Text = "Telefono:";

            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtTelefono.Location = new System.Drawing.Point(120, 102);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(220, 23);


            this.lblCorreo = new System.Windows.Forms.Label();
            this.lblCorreo.AutoSize = true;
            this.lblCorreo.Location = new System.Drawing.Point(12, 135);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Text = "Correo:";

            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.txtCorreo.Location = new System.Drawing.Point(120, 132);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(220, 23);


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
            this.dgv.Location = new System.Drawing.Point(12, 175);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(700, 250);
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Columns.Clear();
            this.dgv.Columns.Add("Nombre", "Nombre");
            this.dgv.Columns.Add("Apellido", "Apellido");
            this.dgv.Columns.Add("Rut", "Rut");
            this.dgv.Columns.Add("Telefono", "Telefono");
            this.dgv.Columns.Add("Correo", "Correo");
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);

            this.Controls.Add(this.lblApellido);
            this.Controls.Add(this.txtApellido);

            this.Controls.Add(this.lblRut);
            this.Controls.Add(this.txtRut);

            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.txtTelefono);

            this.Controls.Add(this.lblCorreo);
            this.Controls.Add(this.txtCorreo);

            // 
            // FormUsuarios
            // 
            this.ClientSize = new System.Drawing.Size(740, 445);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.dgv);
            this.Name = "FormUsuarios";
            this.Text = "FormUsuarios";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}