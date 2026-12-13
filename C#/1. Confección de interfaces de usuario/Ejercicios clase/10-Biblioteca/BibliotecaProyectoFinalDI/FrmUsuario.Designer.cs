namespace BibliotecaProyectoFinalDI
{
    partial class FrmUsuario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUsuario));
            this.TxtBoxBusqueda = new System.Windows.Forms.TextBox();
            this.LBusqueda = new System.Windows.Forms.Label();
            this.ListViewUsuarios = new System.Windows.Forms.ListView();
            this.Tipo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Nombre = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Departamento = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.FechaSancion = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.PcbLupa = new System.Windows.Forms.PictureBox();
            this.BtnAgregar = new System.Windows.Forms.Button();
            this.ContextMnuOpciones = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ContextMnuModificar = new System.Windows.Forms.ToolStripMenuItem();
            this.ContextMnuBorrar = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.PcbLupa)).BeginInit();
            this.ContextMnuOpciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // TxtBoxBusqueda
            // 
            this.TxtBoxBusqueda.Location = new System.Drawing.Point(557, 38);
            this.TxtBoxBusqueda.Name = "TxtBoxBusqueda";
            this.TxtBoxBusqueda.Size = new System.Drawing.Size(168, 20);
            this.TxtBoxBusqueda.TabIndex = 0;
            this.TxtBoxBusqueda.TextChanged += new System.EventHandler(this.TxtBoxBusqueda_TextChanged);
            // 
            // LBusqueda
            // 
            this.LBusqueda.AutoSize = true;
            this.LBusqueda.Location = new System.Drawing.Point(496, 45);
            this.LBusqueda.Name = "LBusqueda";
            this.LBusqueda.Size = new System.Drawing.Size(55, 13);
            this.LBusqueda.TabIndex = 1;
            this.LBusqueda.Text = "Busqueda";
            // 
            // ListViewUsuarios
            // 
            this.ListViewUsuarios.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Tipo,
            this.Nombre,
            this.Departamento,
            this.FechaSancion});
            this.ListViewUsuarios.Location = new System.Drawing.Point(165, 77);
            this.ListViewUsuarios.Name = "ListViewUsuarios";
            this.ListViewUsuarios.Size = new System.Drawing.Size(560, 335);
            this.ListViewUsuarios.TabIndex = 2;
            this.ListViewUsuarios.UseCompatibleStateImageBehavior = false;
            this.ListViewUsuarios.View = System.Windows.Forms.View.Details;
            this.ListViewUsuarios.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ListViewUsuarios_MouseClick);
            // 
            // Tipo
            // 
            this.Tipo.Text = "Tipo";
            this.Tipo.Width = 116;
            // 
            // Nombre
            // 
            this.Nombre.Text = "Nombre";
            this.Nombre.Width = 105;
            // 
            // Departamento
            // 
            this.Departamento.Text = "Departamento";
            this.Departamento.Width = 203;
            // 
            // FechaSancion
            // 
            this.FechaSancion.Text = "Fecha de sanción";
            this.FechaSancion.Width = 240;
            // 
            // PcbLupa
            // 
            this.PcbLupa.Image = ((System.Drawing.Image)(resources.GetObject("PcbLupa.Image")));
            this.PcbLupa.InitialImage = ((System.Drawing.Image)(resources.GetObject("PcbLupa.InitialImage")));
            this.PcbLupa.Location = new System.Drawing.Point(731, 38);
            this.PcbLupa.Name = "PcbLupa";
            this.PcbLupa.Size = new System.Drawing.Size(17, 17);
            this.PcbLupa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PcbLupa.TabIndex = 3;
            this.PcbLupa.TabStop = false;
            this.PcbLupa.UseWaitCursor = true;
            this.PcbLupa.WaitOnLoad = true;
            // 
            // BtnAgregar
            // 
            this.BtnAgregar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnAgregar.BackgroundImage")));
            this.BtnAgregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BtnAgregar.Location = new System.Drawing.Point(80, 366);
            this.BtnAgregar.Name = "BtnAgregar";
            this.BtnAgregar.Size = new System.Drawing.Size(49, 46);
            this.BtnAgregar.TabIndex = 4;
            this.BtnAgregar.UseVisualStyleBackColor = true;
            this.BtnAgregar.Click += new System.EventHandler(this.BtnAgregar_Click);
            // 
            // ContextMnuOpciones
            // 
            this.ContextMnuOpciones.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ContextMnuModificar,
            this.ContextMnuBorrar});
            this.ContextMnuOpciones.Name = "ContextMnuOpciones";
            this.ContextMnuOpciones.Size = new System.Drawing.Size(181, 70);
            // 
            // ContextMnuModificar
            // 
            this.ContextMnuModificar.Name = "ContextMnuModificar";
            this.ContextMnuModificar.Size = new System.Drawing.Size(180, 22);
            this.ContextMnuModificar.Text = "Modificar";
            this.ContextMnuModificar.Click += new System.EventHandler(this.ContextMnuModificar_Click);
            // 
            // ContextMnuBorrar
            // 
            this.ContextMnuBorrar.Name = "ContextMnuBorrar";
            this.ContextMnuBorrar.Size = new System.Drawing.Size(180, 22);
            this.ContextMnuBorrar.Text = "Borrar";
            this.ContextMnuBorrar.Click += new System.EventHandler(this.ContextMnuBorrar_Click);
            // 
            // FrmUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnAgregar);
            this.Controls.Add(this.PcbLupa);
            this.Controls.Add(this.ListViewUsuarios);
            this.Controls.Add(this.LBusqueda);
            this.Controls.Add(this.TxtBoxBusqueda);
            this.Name = "FrmUsuario";
            this.Text = "FrmUsuario";
            this.Load += new System.EventHandler(this.FrmUsuario_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PcbLupa)).EndInit();
            this.ContextMnuOpciones.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TxtBoxBusqueda;
        private System.Windows.Forms.Label LBusqueda;
        private System.Windows.Forms.ListView ListViewUsuarios;
        private System.Windows.Forms.PictureBox PcbLupa;
        private System.Windows.Forms.ColumnHeader Tipo;
        private System.Windows.Forms.ColumnHeader Nombre;
        private System.Windows.Forms.ColumnHeader Departamento;
        private System.Windows.Forms.ColumnHeader FechaSancion;
        private System.Windows.Forms.Button BtnAgregar;
        private System.Windows.Forms.ContextMenuStrip ContextMnuOpciones;
        private System.Windows.Forms.ToolStripMenuItem ContextMnuModificar;
        private System.Windows.Forms.ToolStripMenuItem ContextMnuBorrar;
    }
}