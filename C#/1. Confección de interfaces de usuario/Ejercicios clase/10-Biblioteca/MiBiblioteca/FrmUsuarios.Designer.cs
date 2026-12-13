namespace MiBiblioteca
{
    partial class FrmUsuarios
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
            this.lsvUsuarios = new System.Windows.Forms.ListView();
            this.colNombre = new System.Windows.Forms.ColumnHeader();
            this.colTipo = new System.Windows.Forms.ColumnHeader();
            this.colDepto = new System.Windows.Forms.ColumnHeader();
            this.colSancion = new System.Windows.Forms.ColumnHeader();
            this.grpBuscar = new System.Windows.Forms.GroupBox();
            this.btnVerTodos = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.chkSancion = new System.Windows.Forms.CheckBox();
            this.dtpSancion = new System.Windows.Forms.DateTimePicker();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnAlta = new System.Windows.Forms.Button();
            this.txtDepartamento = new System.Windows.Forms.TextBox();
            this.lblDepto = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.grpBuscar.SuspendLayout();
            this.grpDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // lsvUsuarios
            // 
            this.lsvUsuarios.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colNombre,
            this.colTipo,
            this.colDepto,
            this.colSancion});
            this.lsvUsuarios.FullRowSelect = true;
            this.lsvUsuarios.GridLines = true;
            this.helpProvider1.SetHelpString(this.lsvUsuarios, "Listado de usuarios registrados. Haz clic en una fila para cargarla en el formulario y modificarla o borrarla.");
            this.lsvUsuarios.HideSelection = false;
            this.lsvUsuarios.Location = new System.Drawing.Point(16, 82);
            this.lsvUsuarios.MultiSelect = false;
            this.lsvUsuarios.Name = "lsvUsuarios";
            this.helpProvider1.SetShowHelp(this.lsvUsuarios, true);
            this.lsvUsuarios.Size = new System.Drawing.Size(510, 360);
            this.lsvUsuarios.TabIndex = 1;
            this.lsvUsuarios.UseCompatibleStateImageBehavior = false;
            this.lsvUsuarios.View = System.Windows.Forms.View.Details;
            this.lsvUsuarios.SelectedIndexChanged += new System.EventHandler(this.lsvUsuarios_SelectedIndexChanged);
            // 
            // colNombre
            // 
            this.colNombre.Text = "Nombre";
            this.colNombre.Width = 175;
            // 
            // colTipo
            // 
            this.colTipo.Text = "Tipo";
            this.colTipo.Width = 85;
            // 
            // colDepto
            // 
            this.colDepto.Text = "Departamento";
            this.colDepto.Width = 130;
            // 
            // colSancion
            // 
            this.colSancion.Text = "Sanción hasta";
            this.colSancion.Width = 110;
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
            this.grpBuscar.Text = "Buscar usuario por nombre";
            // 
            // txtBuscar
            // 
            this.helpProvider1.SetHelpString(this.txtBuscar, "Introduce parte o todo el nombre del usuario a buscar.");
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
            this.grpDatos.Controls.Add(this.chkSancion);
            this.grpDatos.Controls.Add(this.dtpSancion);
            this.grpDatos.Controls.Add(this.btnLimpiar);
            this.grpDatos.Controls.Add(this.btnBorrar);
            this.grpDatos.Controls.Add(this.btnModificar);
            this.grpDatos.Controls.Add(this.btnAlta);
            this.grpDatos.Controls.Add(this.txtDepartamento);
            this.grpDatos.Controls.Add(this.lblDepto);
            this.grpDatos.Controls.Add(this.txtNombre);
            this.grpDatos.Controls.Add(this.lblNombre);
            this.grpDatos.Controls.Add(this.cmbTipo);
            this.grpDatos.Controls.Add(this.lblTipo);
            this.grpDatos.Location = new System.Drawing.Point(542, 12);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(280, 430);
            this.grpDatos.TabIndex = 2;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos del usuario";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(18, 30);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(92, 15);
            this.lblTipo.TabIndex = 0;
            this.lblTipo.Text = "Tipo de usuario:";
            // 
            // cmbTipo
            // 
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.helpProvider1.SetHelpString(this.cmbTipo, "Selecciona si el usuario es Alumno, Pas o Profesor.");
            this.cmbTipo.Items.AddRange(new object[] {
            "Alumno",
            "Pas",
            "Profesor"});
            this.cmbTipo.Location = new System.Drawing.Point(18, 50);
            this.cmbTipo.Name = "cmbTipo";
            this.helpProvider1.SetShowHelp(this.cmbTipo, true);
            this.cmbTipo.Size = new System.Drawing.Size(240, 23);
            this.cmbTipo.TabIndex = 1;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(18, 88);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(55, 15);
            this.lblNombre.TabIndex = 2;
            this.lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            this.helpProvider1.SetHelpString(this.txtNombre, "Nombre completo del usuario. No puede repetirse.");
            this.txtNombre.Location = new System.Drawing.Point(18, 108);
            this.txtNombre.Name = "txtNombre";
            this.helpProvider1.SetShowHelp(this.txtNombre, true);
            this.txtNombre.Size = new System.Drawing.Size(240, 22);
            this.txtNombre.TabIndex = 3;
            // 
            // lblDepto
            // 
            this.lblDepto.AutoSize = true;
            this.lblDepto.Location = new System.Drawing.Point(18, 145);
            this.lblDepto.Name = "lblDepto";
            this.lblDepto.Size = new System.Drawing.Size(87, 15);
            this.lblDepto.TabIndex = 4;
            this.lblDepto.Text = "Departamento:";
            // 
            // txtDepartamento
            // 
            this.helpProvider1.SetHelpString(this.txtDepartamento, "Departamento al que pertenece (ej. Informatica, Secretaria...).");
            this.txtDepartamento.Location = new System.Drawing.Point(18, 165);
            this.txtDepartamento.Name = "txtDepartamento";
            this.helpProvider1.SetShowHelp(this.txtDepartamento, true);
            this.txtDepartamento.Size = new System.Drawing.Size(240, 22);
            this.txtDepartamento.TabIndex = 5;
            // 
            // chkSancion
            // 
            this.chkSancion.AutoSize = true;
            this.chkSancion.Location = new System.Drawing.Point(18, 205);
            this.chkSancion.Name = "chkSancion";
            this.chkSancion.Size = new System.Drawing.Size(142, 19);
            this.chkSancion.TabIndex = 6;
            this.chkSancion.Text = "Tiene fecha de sanción";
            this.chkSancion.UseVisualStyleBackColor = true;
            this.chkSancion.CheckedChanged += new System.EventHandler(this.chkSancion_CheckedChanged);
            // 
            // dtpSancion
            // 
            this.dtpSancion.Enabled = false;
            this.dtpSancion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSancion.Location = new System.Drawing.Point(18, 230);
            this.dtpSancion.Name = "dtpSancion";
            this.dtpSancion.Size = new System.Drawing.Size(240, 22);
            this.dtpSancion.TabIndex = 7;
            // 
            // btnAlta
            // 
            this.btnAlta.Location = new System.Drawing.Point(18, 280);
            this.btnAlta.Name = "btnAlta";
            this.btnAlta.Size = new System.Drawing.Size(114, 34);
            this.btnAlta.TabIndex = 8;
            this.btnAlta.Text = "Dar de alta";
            this.btnAlta.UseVisualStyleBackColor = true;
            this.btnAlta.Click += new System.EventHandler(this.btnAlta_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(144, 280);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(114, 34);
            this.btnModificar.TabIndex = 9;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnBorrar
            // 
            this.btnBorrar.Location = new System.Drawing.Point(18, 326);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(114, 34);
            this.btnBorrar.TabIndex = 10;
            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.UseVisualStyleBackColor = true;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(144, 326);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(114, 34);
            this.btnLimpiar.TabIndex = 11;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // FrmUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(838, 458);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.grpBuscar);
            this.Controls.Add(this.lsvUsuarios);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmUsuarios";
            this.Text = "Gestión de Usuarios";
            this.Load += new System.EventHandler(this.FrmUsuarios_Load);
            this.grpBuscar.ResumeLayout(false);
            this.grpBuscar.PerformLayout();
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.ListView lsvUsuarios;
        private System.Windows.Forms.ColumnHeader colNombre;
        private System.Windows.Forms.ColumnHeader colTipo;
        private System.Windows.Forms.ColumnHeader colDepto;
        private System.Windows.Forms.ColumnHeader colSancion;
        private System.Windows.Forms.GroupBox grpBuscar;
        private System.Windows.Forms.Button btnVerTodos;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtDepartamento;
        private System.Windows.Forms.Label lblDepto;
        private System.Windows.Forms.CheckBox chkSancion;
        private System.Windows.Forms.DateTimePicker dtpSancion;
        private System.Windows.Forms.Button btnAlta;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}
