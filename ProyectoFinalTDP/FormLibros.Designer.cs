namespace ProyectoFinalTDP
{
    partial class FormLibros
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo; private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblAutor; private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.Label lblISBN; private System.Windows.Forms.TextBox txtISBN;
        private System.Windows.Forms.Label lblCategoria; private System.Windows.Forms.TextBox txtCategoria;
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(12, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Titulo:";

            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.txtTitulo.Location = new System.Drawing.Point(120, 12);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(220, 23);


            this.lblAutor = new System.Windows.Forms.Label();
            this.lblAutor.AutoSize = true;
            this.lblAutor.Location = new System.Drawing.Point(12, 45);
            this.lblAutor.Name = "lblAutor";
            this.lblAutor.Text = "Autor:";

            this.txtAutor = new System.Windows.Forms.TextBox();
            this.txtAutor.Location = new System.Drawing.Point(120, 42);
            this.txtAutor.Name = "txtAutor";
            this.txtAutor.Size = new System.Drawing.Size(220, 23);


            this.lblISBN = new System.Windows.Forms.Label();
            this.lblISBN.AutoSize = true;
            this.lblISBN.Location = new System.Drawing.Point(12, 75);
            this.lblISBN.Name = "lblISBN";
            this.lblISBN.Text = "ISBN:";

            this.txtISBN = new System.Windows.Forms.TextBox();
            this.txtISBN.Location = new System.Drawing.Point(120, 72);
            this.txtISBN.Name = "txtISBN";
            this.txtISBN.Size = new System.Drawing.Size(220, 23);


            this.lblCategoria = new System.Windows.Forms.Label();
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(12, 105);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Text = "Categoria:";

            this.txtCategoria = new System.Windows.Forms.TextBox();
            this.txtCategoria.Location = new System.Drawing.Point(120, 102);
            this.txtCategoria.Name = "txtCategoria";
            this.txtCategoria.Size = new System.Drawing.Size(220, 23);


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
            this.dgv.Columns.Add("Titulo", "Titulo");
            this.dgv.Columns.Add("Autor", "Autor");
            this.dgv.Columns.Add("ISBN", "ISBN");
            this.dgv.Columns.Add("Categoria", "Categoria");
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.txtTitulo);

            this.Controls.Add(this.lblAutor);
            this.Controls.Add(this.txtAutor);

            this.Controls.Add(this.lblISBN);
            this.Controls.Add(this.txtISBN);

            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.txtCategoria);

            // 
            // FormLibros
            // 
            this.ClientSize = new System.Drawing.Size(740, 415);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.dgv);
            this.Name = "FormLibros";
            this.Text = "FormLibros";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}