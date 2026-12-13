namespace MiBiblioteca
{
    partial class FrmLibros
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lsvLibros = new System.Windows.Forms.ListView();
            this.colId = new System.Windows.Forms.ColumnHeader();
            this.colTitulo = new System.Windows.Forms.ColumnHeader();
            this.colUbicacion = new System.Windows.Forms.ColumnHeader();
            this.colEstado = new System.Windows.Forms.ColumnHeader();
            this.grpBuscar = new System.Windows.Forms.GroupBox();
            this.btnVerTodos = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnAlta = new System.Windows.Forms.Button();
            this.cmbUbicacion = new System.Windows.Forms.ComboBox();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.grpBuscar.SuspendLayout();
            this.grpDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // lsvLibros
            // 
            this.lsvLibros.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colId,
            this.colTitulo,
            this.colUbicacion,
            this.colEstado});
            this.lsvLibros.FullRowSelect = true;
            this.lsvLibros.GridLines = true;
            this.helpProvider1.SetHelpString(this.lsvLibros, "Listado de libros de la biblioteca. Selecciona uno para modificarlo o borrarlo.");
            this.lsvLibros.HideSelection = false;
            this.lsvLibros.Location = new System.Drawing.Point(16, 82);
            this.lsvLibros.MultiSelect = false;
            this.lsvLibros.Name = "lsvLibros";
            this.helpProvider1.SetShowHelp(this.lsvLibros, true);
            this.lsvLibros.Size = new System.Drawing.Size(510, 360);
            this.lsvLibros.TabIndex = 1;
            this.lsvLibros.UseCompatibleStateImageBehavior = false;
            this.lsvLibros.View = System.Windows.Forms.View.Details;
            this.lsvLibros.SelectedIndexChanged += new System.EventHandler(this.lsvLibros_SelectedIndexChanged);
            // 
            // colId
            // 
            this.colId.Text = "Código";
            this.colId.Width = 70;
            // 
            // colTitulo
            // 
            this.colTitulo.Text = "Título";
            this.colTitulo.Width = 240;
            // 
            // colUbicacion
            // 
            this.colUbicacion.Text = "Ubicación";
            this.colUbicacion.Width = 95;
            // 
            // colEstado
            // 
            this.colEstado.Text = "Estado";
            this.colEstado.Width = 95;
            // 
            // grpBuscar
            // 
            this.grpBuscar.Controls.Add(this.btnVerTodos);
            this.grpBuscar.Controls.Add(this.btnBuscar);
            this.grpBuscar.Controls.Add(this.txtBuscar);
            this.grpBuscar.Location = new System.Drawing.Point(16, 12);
            this.grpBuscar.Name = "grpBuscar";
            this.grpBuscar.Size = new System.Drawing.Size(510, 62);
            this.grpBuscar.TabIndex = 0;
            this.grpBuscar.TabStop = false;
            this.grpBuscar.Text = "Buscar libro por título";
            // 
            // txtBuscar
            // 
            this.helpProvider1.SetHelpString(this.txtBuscar, "Introduce el título o parte del título del libro a buscar.");
            this.txtBuscar.Location = new System.Drawing.Point(14, 24);
            this.txtBuscar.Name = "txtBuscar";
            this.helpProvider1.SetShowHelp(this.txtBuscar, true);
            this.txtBuscar.Size = new System.Drawing.Size(270, 22);
            this.txtBuscar.TabIndex = 0;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(296, 22);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(95, 26);
            this.btnBuscar.TabIndex = 1;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnVerTodos
            // 
            this.btnVerTodos.Location = new System.Drawing.Point(400, 22);
            this.btnVerTodos.Name = "btnVerTodos";
            this.btnVerTodos.Size = new System.Drawing.Size(95, 26);
            this.btnVerTodos.TabIndex = 2;
            this.btnVerTodos.Text = "Ver todos";
            this.btnVerTodos.UseVisualStyleBackColor = true;
            this.btnVerTodos.Click += new System.EventHandler(this.btnVerTodos_Click);
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.btnLimpiar);
            this.grpDatos.Controls.Add(this.btnBorrar);
            this.grpDatos.Controls.Add(this.btnModificar);
            this.grpDatos.Controls.Add(this.btnAlta);
            this.grpDatos.Controls.Add(this.cmbUbicacion);
            this.grpDatos.Controls.Add(this.lblUbicacion);
            this.grpDatos.Controls.Add(this.txtTitulo);
            this.grpDatos.Controls.Add(this.lblTitulo);
            this.grpDatos.Controls.Add(this.txtId);
            this.grpDatos.Controls.Add(this.lblId);
            this.grpDatos.Location = new System.Drawing.Point(542, 12);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(280, 430);
            this.grpDatos.TabIndex = 2;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos del libro";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(18, 30);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(112, 15);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "Código identificador:";
            // 
            // txtId
            // 
            this.helpProvider1.SetHelpString(this.txtId, "Número identificador único del libro (ej. 1234).");
            this.txtId.Location = new System.Drawing.Point(18, 50);
            this.txtId.Name = "txtId";
            this.helpProvider1.SetShowHelp(this.txtId, true);
            this.txtId.Size = new System.Drawing.Size(240, 22);
            this.txtId.TabIndex = 1;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(18, 88);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(40, 15);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "Título:";
            // 
            // txtTitulo
            // 
            this.helpProvider1.SetHelpString(this.txtTitulo, "Título del libro.");
            this.txtTitulo.Location = new System.Drawing.Point(18, 108);
            this.txtTitulo.Name = "txtTitulo";
            this.helpProvider1.SetShowHelp(this.txtTitulo, true);
            this.txtTitulo.Size = new System.Drawing.Size(240, 22);
            this.txtTitulo.TabIndex = 3;
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.Location = new System.Drawing.Point(18, 145);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(63, 15);
            this.lblUbicacion.TabIndex = 4;
            this.lblUbicacion.Text = "Ubicación:";
            // 
            // cmbUbicacion
            // 
            this.cmbUbicacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.helpProvider1.SetHelpString(this.cmbUbicacion, "Indica si el libro está en Sala o en Almacén (influye en los días de préstamo).");
            this.cmbUbicacion.Items.AddRange(new object[] {
            "Sala",
            "Almacén"});
            this.cmbUbicacion.Location = new System.Drawing.Point(18, 165);
            this.cmbUbicacion.Name = "cmbUbicacion";
            this.helpProvider1.SetShowHelp(this.cmbUbicacion, true);
            this.cmbUbicacion.Size = new System.Drawing.Size(240, 23);
            this.cmbUbicacion.TabIndex = 5;
            // 
            // btnAlta
            // 
            this.btnAlta.Location = new System.Drawing.Point(18, 225);
            this.btnAlta.Name = "btnAlta";
            this.btnAlta.Size = new System.Drawing.Size(114, 34);
            this.btnAlta.TabIndex = 6;
            this.btnAlta.Text = "Dar de alta";
            this.btnAlta.UseVisualStyleBackColor = true;
            this.btnAlta.Click += new System.EventHandler(this.btnAlta_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(144, 225);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(114, 34);
            this.btnModificar.TabIndex = 7;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnBorrar
            // 
            this.btnBorrar.Location = new System.Drawing.Point(18, 272);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(114, 34);
            this.btnBorrar.TabIndex = 8;
            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.UseVisualStyleBackColor = true;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(144, 272);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(114, 34);
            this.btnLimpiar.TabIndex = 9;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // FrmLibros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(838, 458);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.grpBuscar);
            this.Controls.Add(this.lsvLibros);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmLibros";
            this.Text = "Gestión de Libros";
            this.Load += new System.EventHandler(this.FrmLibros_Load);
            this.grpBuscar.ResumeLayout(false);
            this.grpBuscar.PerformLayout();
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.ListView lsvLibros;
        private System.Windows.Forms.ColumnHeader colId;
        private System.Windows.Forms.ColumnHeader colTitulo;
        private System.Windows.Forms.ColumnHeader colUbicacion;
        private System.Windows.Forms.ColumnHeader colEstado;
        private System.Windows.Forms.GroupBox grpBuscar;
        private System.Windows.Forms.Button btnVerTodos;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblUbicacion;
        private System.Windows.Forms.ComboBox cmbUbicacion;
        private System.Windows.Forms.Button btnAlta;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}
