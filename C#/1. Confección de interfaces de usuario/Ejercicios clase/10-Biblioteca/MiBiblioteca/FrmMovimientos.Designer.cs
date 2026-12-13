namespace MiBiblioteca
{
    partial class FrmMovimientos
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
            this.lsvMovimientos = new System.Windows.Forms.ListView();
            this.colFecha = new System.Windows.Forms.ColumnHeader();
            this.colTipo = new System.Windows.Forms.ColumnHeader();
            this.colUsuario = new System.Windows.Forms.ColumnHeader();
            this.colDepto = new System.Windows.Forms.ColumnHeader();
            this.colLibro = new System.Windows.Forms.ColumnHeader();
            this.colIdLibro = new System.Windows.Forms.ColumnHeader();
            this.colFechaLim = new System.Windows.Forms.ColumnHeader();
            this.grpFiltros = new System.Windows.Forms.GroupBox();
            this.btnLimpiarFiltros = new System.Windows.Forms.Button();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.dtpFiltroFecha = new System.Windows.Forms.DateTimePicker();
            this.chkFiltrarFecha = new System.Windows.Forms.CheckBox();
            this.cmbFiltroTipo = new System.Windows.Forms.ComboBox();
            this.lblFiltroTipo = new System.Windows.Forms.Label();
            this.txtFiltroDepto = new System.Windows.Forms.TextBox();
            this.lblFiltroDepto = new System.Windows.Forms.Label();
            this.txtFiltroUsuario = new System.Windows.Forms.TextBox();
            this.lblFiltroUsuario = new System.Windows.Forms.Label();
            this.txtFiltroTitulo = new System.Windows.Forms.TextBox();
            this.lblFiltroTitulo = new System.Windows.Forms.Label();
            this.grpEditar = new System.Windows.Forms.GroupBox();
            this.btnGuardarCambio = new System.Windows.Forms.Button();
            this.dtpEditLimite = new System.Windows.Forms.DateTimePicker();
            this.chkEditLimite = new System.Windows.Forms.CheckBox();
            this.dtpEditFecha = new System.Windows.Forms.DateTimePicker();
            this.lblEditFecha = new System.Windows.Forms.Label();
            this.txtEditDepto = new System.Windows.Forms.TextBox();
            this.lblEditDepto = new System.Windows.Forms.Label();
            this.txtEditUsuario = new System.Windows.Forms.TextBox();
            this.lblEditUsuario = new System.Windows.Forms.Label();
            this.cmbEditTipo = new System.Windows.Forms.ComboBox();
            this.lblEditTipo = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.grpFiltros.SuspendLayout();
            this.grpEditar.SuspendLayout();
            this.SuspendLayout();
            // 
            // lsvMovimientos
            // 
            this.lsvMovimientos.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFecha,
            this.colTipo,
            this.colUsuario,
            this.colDepto,
            this.colLibro,
            this.colIdLibro,
            this.colFechaLim});
            this.lsvMovimientos.FullRowSelect = true;
            this.lsvMovimientos.GridLines = true;
            this.helpProvider1.SetHelpString(this.lsvMovimientos, "Histórico de préstamos y devoluciones. Selecciona una fila para modificar sus datos.");
            this.lsvMovimientos.HideSelection = false;
            this.lsvMovimientos.Location = new System.Drawing.Point(14, 114);
            this.lsvMovimientos.MultiSelect = false;
            this.lsvMovimientos.Name = "lsvMovimientos";
            this.helpProvider1.SetShowHelp(this.lsvMovimientos, true);
            this.lsvMovimientos.Size = new System.Drawing.Size(670, 345);
            this.lsvMovimientos.TabIndex = 1;
            this.lsvMovimientos.UseCompatibleStateImageBehavior = false;
            this.lsvMovimientos.View = System.Windows.Forms.View.Details;
            this.lsvMovimientos.SelectedIndexChanged += new System.EventHandler(this.lsvMovimientos_SelectedIndexChanged);
            // 
            // colFecha
            // 
            this.colFecha.Text = "Fecha";
            this.colFecha.Width = 82;
            // 
            // colTipo
            // 
            this.colTipo.Text = "Tipo";
            this.colTipo.Width = 75;
            // 
            // colUsuario
            // 
            this.colUsuario.Text = "Usuario";
            this.colUsuario.Width = 145;
            // 
            // colDepto
            // 
            this.colDepto.Text = "Departamento";
            this.colDepto.Width = 100;
            // 
            // colLibro
            // 
            this.colLibro.Text = "Libro";
            this.colLibro.Width = 135;
            // 
            // colIdLibro
            // 
            this.colIdLibro.Text = "Id";
            this.colIdLibro.Width = 45;
            // 
            // colFechaLim
            // 
            this.colFechaLim.Text = "F. Límite";
            this.colFechaLim.Width = 80;
            // 
            // grpFiltros
            // 
            this.grpFiltros.Controls.Add(this.btnLimpiarFiltros);
            this.grpFiltros.Controls.Add(this.btnFiltrar);
            this.grpFiltros.Controls.Add(this.dtpFiltroFecha);
            this.grpFiltros.Controls.Add(this.chkFiltrarFecha);
            this.grpFiltros.Controls.Add(this.cmbFiltroTipo);
            this.grpFiltros.Controls.Add(this.lblFiltroTipo);
            this.grpFiltros.Controls.Add(this.txtFiltroDepto);
            this.grpFiltros.Controls.Add(this.lblFiltroDepto);
            this.grpFiltros.Controls.Add(this.txtFiltroUsuario);
            this.grpFiltros.Controls.Add(this.lblFiltroUsuario);
            this.grpFiltros.Controls.Add(this.txtFiltroTitulo);
            this.grpFiltros.Controls.Add(this.lblFiltroTitulo);
            this.grpFiltros.Location = new System.Drawing.Point(14, 10);
            this.grpFiltros.Name = "grpFiltros";
            this.grpFiltros.Size = new System.Drawing.Size(916, 96);
            this.grpFiltros.TabIndex = 0;
            this.grpFiltros.TabStop = false;
            this.grpFiltros.Text = "Búsqueda y filtros de movimientos";
            // 
            // lblFiltroTitulo
            // 
            this.lblFiltroTitulo.AutoSize = true;
            this.lblFiltroTitulo.Location = new System.Drawing.Point(14, 24);
            this.lblFiltroTitulo.Name = "lblFiltroTitulo";
            this.lblFiltroTitulo.Size = new System.Drawing.Size(68, 15);
            this.lblFiltroTitulo.TabIndex = 0;
            this.lblFiltroTitulo.Text = "Título libro:";
            // 
            // txtFiltroTitulo
            // 
            this.helpProvider1.SetHelpString(this.txtFiltroTitulo, "Filtra movimientos por título del libro.");
            this.txtFiltroTitulo.Location = new System.Drawing.Point(14, 44);
            this.txtFiltroTitulo.Name = "txtFiltroTitulo";
            this.helpProvider1.SetShowHelp(this.txtFiltroTitulo, true);
            this.txtFiltroTitulo.Size = new System.Drawing.Size(150, 22);
            this.txtFiltroTitulo.TabIndex = 1;
            // 
            // lblFiltroUsuario
            // 
            this.lblFiltroUsuario.AutoSize = true;
            this.lblFiltroUsuario.Location = new System.Drawing.Point(176, 24);
            this.lblFiltroUsuario.Name = "lblFiltroUsuario";
            this.lblFiltroUsuario.Size = new System.Drawing.Size(49, 15);
            this.lblFiltroUsuario.TabIndex = 2;
            this.lblFiltroUsuario.Text = "Usuario:";
            // 
            // txtFiltroUsuario
            // 
            this.txtFiltroUsuario.Location = new System.Drawing.Point(176, 44);
            this.txtFiltroUsuario.Name = "txtFiltroUsuario";
            this.txtFiltroUsuario.Size = new System.Drawing.Size(145, 22);
            this.txtFiltroUsuario.TabIndex = 3;
            // 
            // lblFiltroDepto
            // 
            this.lblFiltroDepto.AutoSize = true;
            this.lblFiltroDepto.Location = new System.Drawing.Point(333, 24);
            this.lblFiltroDepto.Name = "lblFiltroDepto";
            this.lblFiltroDepto.Size = new System.Drawing.Size(85, 15);
            this.lblFiltroDepto.TabIndex = 4;
            this.lblFiltroDepto.Text = "Departamento:";
            // 
            // txtFiltroDepto
            // 
            this.txtFiltroDepto.Location = new System.Drawing.Point(333, 44);
            this.txtFiltroDepto.Name = "txtFiltroDepto";
            this.txtFiltroDepto.Size = new System.Drawing.Size(125, 22);
            this.txtFiltroDepto.TabIndex = 5;
            // 
            // lblFiltroTipo
            // 
            this.lblFiltroTipo.AutoSize = true;
            this.lblFiltroTipo.Location = new System.Drawing.Point(470, 24);
            this.lblFiltroTipo.Name = "lblFiltroTipo";
            this.lblFiltroTipo.Size = new System.Drawing.Size(34, 15);
            this.lblFiltroTipo.TabIndex = 6;
            this.lblFiltroTipo.Text = "Tipo:";
            // 
            // cmbFiltroTipo
            // 
            this.cmbFiltroTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroTipo.Items.AddRange(new object[] {
            "Todos",
            "prestamo",
            "devolucion"});
            this.cmbFiltroTipo.Location = new System.Drawing.Point(470, 44);
            this.cmbFiltroTipo.Name = "cmbFiltroTipo";
            this.cmbFiltroTipo.Size = new System.Drawing.Size(105, 23);
            this.cmbFiltroTipo.TabIndex = 7;
            // 
            // chkFiltrarFecha
            // 
            this.chkFiltrarFecha.AutoSize = true;
            this.chkFiltrarFecha.Location = new System.Drawing.Point(588, 22);
            this.chkFiltrarFecha.Name = "chkFiltrarFecha";
            this.chkFiltrarFecha.Size = new System.Drawing.Size(92, 19);
            this.chkFiltrarFecha.TabIndex = 8;
            this.chkFiltrarFecha.Text = "Filtrar fecha:";
            this.chkFiltrarFecha.UseVisualStyleBackColor = true;
            this.chkFiltrarFecha.CheckedChanged += new System.EventHandler(this.chkFiltrarFecha_CheckedChanged);
            // 
            // dtpFiltroFecha
            // 
            this.dtpFiltroFecha.Enabled = false;
            this.dtpFiltroFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFiltroFecha.Location = new System.Drawing.Point(588, 44);
            this.dtpFiltroFecha.Name = "dtpFiltroFecha";
            this.dtpFiltroFecha.Size = new System.Drawing.Size(110, 22);
            this.dtpFiltroFecha.TabIndex = 9;
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Location = new System.Drawing.Point(714, 41);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(90, 28);
            this.btnFiltrar.TabIndex = 10;
            this.btnFiltrar.Text = "Buscar";
            this.btnFiltrar.UseVisualStyleBackColor = true;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // btnLimpiarFiltros
            // 
            this.btnLimpiarFiltros.Location = new System.Drawing.Point(812, 41);
            this.btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            this.btnLimpiarFiltros.Size = new System.Drawing.Size(90, 28);
            this.btnLimpiarFiltros.TabIndex = 11;
            this.btnLimpiarFiltros.Text = "Ver todos";
            this.btnLimpiarFiltros.UseVisualStyleBackColor = true;
            this.btnLimpiarFiltros.Click += new System.EventHandler(this.btnLimpiarFiltros_Click);
            // 
            // grpEditar
            // 
            this.grpEditar.Controls.Add(this.btnGuardarCambio);
            this.grpEditar.Controls.Add(this.dtpEditLimite);
            this.grpEditar.Controls.Add(this.chkEditLimite);
            this.grpEditar.Controls.Add(this.dtpEditFecha);
            this.grpEditar.Controls.Add(this.lblEditFecha);
            this.grpEditar.Controls.Add(this.txtEditDepto);
            this.grpEditar.Controls.Add(this.lblEditDepto);
            this.grpEditar.Controls.Add(this.txtEditUsuario);
            this.grpEditar.Controls.Add(this.lblEditUsuario);
            this.grpEditar.Controls.Add(this.cmbEditTipo);
            this.grpEditar.Controls.Add(this.lblEditTipo);
            this.grpEditar.Location = new System.Drawing.Point(696, 114);
            this.grpEditar.Name = "grpEditar";
            this.grpEditar.Size = new System.Drawing.Size(234, 345);
            this.grpEditar.TabIndex = 2;
            this.grpEditar.TabStop = false;
            this.grpEditar.Text = "Modificar movimiento";
            // 
            // lblEditTipo
            // 
            this.lblEditTipo.AutoSize = true;
            this.lblEditTipo.Location = new System.Drawing.Point(14, 28);
            this.lblEditTipo.Name = "lblEditTipo";
            this.lblEditTipo.Size = new System.Drawing.Size(34, 15);
            this.lblEditTipo.TabIndex = 0;
            this.lblEditTipo.Text = "Tipo:";
            // 
            // cmbEditTipo
            // 
            this.cmbEditTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEditTipo.Items.AddRange(new object[] {
            "prestamo",
            "devolucion"});
            this.cmbEditTipo.Location = new System.Drawing.Point(14, 48);
            this.cmbEditTipo.Name = "cmbEditTipo";
            this.cmbEditTipo.Size = new System.Drawing.Size(204, 23);
            this.cmbEditTipo.TabIndex = 1;
            // 
            // lblEditUsuario
            // 
            this.lblEditUsuario.AutoSize = true;
            this.lblEditUsuario.Location = new System.Drawing.Point(14, 80);
            this.lblEditUsuario.Name = "lblEditUsuario";
            this.lblEditUsuario.Size = new System.Drawing.Size(49, 15);
            this.lblEditUsuario.TabIndex = 2;
            this.lblEditUsuario.Text = "Usuario:";
            // 
            // txtEditUsuario
            // 
            this.txtEditUsuario.Location = new System.Drawing.Point(14, 100);
            this.txtEditUsuario.Name = "txtEditUsuario";
            this.txtEditUsuario.Size = new System.Drawing.Size(204, 22);
            this.txtEditUsuario.TabIndex = 3;
            // 
            // lblEditDepto
            // 
            this.lblEditDepto.AutoSize = true;
            this.lblEditDepto.Location = new System.Drawing.Point(14, 132);
            this.lblEditDepto.Name = "lblEditDepto";
            this.lblEditDepto.Size = new System.Drawing.Size(85, 15);
            this.lblEditDepto.TabIndex = 4;
            this.lblEditDepto.Text = "Departamento:";
            // 
            // txtEditDepto
            // 
            this.txtEditDepto.Location = new System.Drawing.Point(14, 152);
            this.txtEditDepto.Name = "txtEditDepto";
            this.txtEditDepto.Size = new System.Drawing.Size(204, 22);
            this.txtEditDepto.TabIndex = 5;
            // 
            // lblEditFecha
            // 
            this.lblEditFecha.AutoSize = true;
            this.lblEditFecha.Location = new System.Drawing.Point(14, 184);
            this.lblEditFecha.Name = "lblEditFecha";
            this.lblEditFecha.Size = new System.Drawing.Size(118, 15);
            this.lblEditFecha.TabIndex = 6;
            this.lblEditFecha.Text = "Fecha de movimiento:";
            // 
            // dtpEditFecha
            // 
            this.dtpEditFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEditFecha.Location = new System.Drawing.Point(14, 204);
            this.dtpEditFecha.Name = "dtpEditFecha";
            this.dtpEditFecha.Size = new System.Drawing.Size(204, 22);
            this.dtpEditFecha.TabIndex = 7;
            // 
            // chkEditLimite
            // 
            this.chkEditLimite.AutoSize = true;
            this.chkEditLimite.Location = new System.Drawing.Point(14, 238);
            this.chkEditLimite.Name = "chkEditLimite";
            this.chkEditLimite.Size = new System.Drawing.Size(128, 19);
            this.chkEditLimite.TabIndex = 8;
            this.chkEditLimite.Text = "Fecha límite devol.:";
            this.chkEditLimite.UseVisualStyleBackColor = true;
            this.chkEditLimite.CheckedChanged += new System.EventHandler(this.chkEditLimite_CheckedChanged);
            // 
            // dtpEditLimite
            // 
            this.dtpEditLimite.Enabled = false;
            this.dtpEditLimite.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEditLimite.Location = new System.Drawing.Point(14, 262);
            this.dtpEditLimite.Name = "dtpEditLimite";
            this.dtpEditLimite.Size = new System.Drawing.Size(204, 22);
            this.dtpEditLimite.TabIndex = 9;
            // 
            // btnGuardarCambio
            // 
            this.btnGuardarCambio.Location = new System.Drawing.Point(14, 298);
            this.btnGuardarCambio.Name = "btnGuardarCambio";
            this.btnGuardarCambio.Size = new System.Drawing.Size(204, 34);
            this.btnGuardarCambio.TabIndex = 10;
            this.btnGuardarCambio.Text = "Guardar modificación";
            this.btnGuardarCambio.UseVisualStyleBackColor = true;
            this.btnGuardarCambio.Click += new System.EventHandler(this.btnGuardarCambio_Click);
            // 
            // FrmMovimientos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 474);
            this.Controls.Add(this.grpEditar);
            this.Controls.Add(this.grpFiltros);
            this.Controls.Add(this.lsvMovimientos);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmMovimientos";
            this.Text = "Histórico y Búsqueda de Movimientos";
            this.Load += new System.EventHandler(this.FrmMovimientos_Load);
            this.grpFiltros.ResumeLayout(false);
            this.grpFiltros.PerformLayout();
            this.grpEditar.ResumeLayout(false);
            this.grpEditar.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.ListView lsvMovimientos;
        private System.Windows.Forms.ColumnHeader colFecha;
        private System.Windows.Forms.ColumnHeader colTipo;
        private System.Windows.Forms.ColumnHeader colUsuario;
        private System.Windows.Forms.ColumnHeader colDepto;
        private System.Windows.Forms.ColumnHeader colLibro;
        private System.Windows.Forms.ColumnHeader colIdLibro;
        private System.Windows.Forms.ColumnHeader colFechaLim;
        private System.Windows.Forms.GroupBox grpFiltros;
        private System.Windows.Forms.Label lblFiltroTitulo;
        private System.Windows.Forms.TextBox txtFiltroTitulo;
        private System.Windows.Forms.Label lblFiltroUsuario;
        private System.Windows.Forms.TextBox txtFiltroUsuario;
        private System.Windows.Forms.Label lblFiltroDepto;
        private System.Windows.Forms.TextBox txtFiltroDepto;
        private System.Windows.Forms.Label lblFiltroTipo;
        private System.Windows.Forms.ComboBox cmbFiltroTipo;
        private System.Windows.Forms.CheckBox chkFiltrarFecha;
        private System.Windows.Forms.DateTimePicker dtpFiltroFecha;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Button btnLimpiarFiltros;
        private System.Windows.Forms.GroupBox grpEditar;
        private System.Windows.Forms.Label lblEditTipo;
        private System.Windows.Forms.ComboBox cmbEditTipo;
        private System.Windows.Forms.Label lblEditUsuario;
        private System.Windows.Forms.TextBox txtEditUsuario;
        private System.Windows.Forms.Label lblEditDepto;
        private System.Windows.Forms.TextBox txtEditDepto;
        private System.Windows.Forms.Label lblEditFecha;
        private System.Windows.Forms.DateTimePicker dtpEditFecha;
        private System.Windows.Forms.CheckBox chkEditLimite;
        private System.Windows.Forms.DateTimePicker dtpEditLimite;
        private System.Windows.Forms.Button btnGuardarCambio;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}
