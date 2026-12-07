namespace BibliotecaProyectoFinalDI
{
    partial class FrmLibro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLibro));
            this.BtnAgregar = new System.Windows.Forms.Button();
            this.PcbLupa = new System.Windows.Forms.PictureBox();
            this.ListViewLibros = new System.Windows.Forms.ListView();
            this.Ubicacion = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Titulo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Alquilado = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.LBusqueda = new System.Windows.Forms.Label();
            this.TxtBoxBusqueda = new System.Windows.Forms.TextBox();
            this.ContextMnuOpciones = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ContextMnuModificar = new System.Windows.Forms.ToolStripMenuItem();
            this.ContextMnuBorrar = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.PcbLupa)).BeginInit();
            this.ContextMnuOpciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // BtnAgregar
            // 
            this.BtnAgregar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnAgregar.BackgroundImage")));
            this.BtnAgregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BtnAgregar.Location = new System.Drawing.Point(66, 366);
            this.BtnAgregar.Name = "BtnAgregar";
            this.BtnAgregar.Size = new System.Drawing.Size(49, 46);
            this.BtnAgregar.TabIndex = 9;
            this.BtnAgregar.UseVisualStyleBackColor = true;
            this.BtnAgregar.Click += new System.EventHandler(this.BtnAgregar_Click);
            // 
            // PcbLupa
            // 
            this.PcbLupa.Image = ((System.Drawing.Image)(resources.GetObject("PcbLupa.Image")));
            this.PcbLupa.InitialImage = ((System.Drawing.Image)(resources.GetObject("PcbLupa.InitialImage")));
            this.PcbLupa.Location = new System.Drawing.Point(717, 38);
            this.PcbLupa.Name = "PcbLupa";
            this.PcbLupa.Size = new System.Drawing.Size(17, 17);
            this.PcbLupa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PcbLupa.TabIndex = 8;
            this.PcbLupa.TabStop = false;
            this.PcbLupa.UseWaitCursor = true;
            this.PcbLupa.WaitOnLoad = true;
            // 
            // ListViewLibros
            // 
            this.ListViewLibros.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Ubicacion,
            this.Titulo,
            this.Id,
            this.Alquilado});
            this.ListViewLibros.Location = new System.Drawing.Point(151, 77);
            this.ListViewLibros.Name = "ListViewLibros";
            this.ListViewLibros.Size = new System.Drawing.Size(560, 335);
            this.ListViewLibros.TabIndex = 7;
            this.ListViewLibros.UseCompatibleStateImageBehavior = false;
            this.ListViewLibros.View = System.Windows.Forms.View.Details;
            this.ListViewLibros.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ListViewLibros_MouseClick);
            // 
            // Ubicacion
            // 
            this.Ubicacion.Text = "Ubicacion";
            this.Ubicacion.Width = 81;
            // 
            // Titulo
            // 
            this.Titulo.Text = "Título";
            this.Titulo.Width = 111;
            // 
            // Id
            // 
            this.Id.Text = "Id";
            this.Id.Width = 124;
            // 
            // Alquilado
            // 
            this.Alquilado.Text = "Alquilado";
            this.Alquilado.Width = 240;
            // 
            // LBusqueda
            // 
            this.LBusqueda.AutoSize = true;
            this.LBusqueda.Location = new System.Drawing.Point(482, 45);
            this.LBusqueda.Name = "LBusqueda";
            this.LBusqueda.Size = new System.Drawing.Size(55, 13);
            this.LBusqueda.TabIndex = 6;
            this.LBusqueda.Text = "Busqueda";
            // 
            // TxtBoxBusqueda
            // 
            this.TxtBoxBusqueda.Location = new System.Drawing.Point(543, 38);
            this.TxtBoxBusqueda.Name = "TxtBoxBusqueda";
            this.TxtBoxBusqueda.Size = new System.Drawing.Size(168, 20);
            this.TxtBoxBusqueda.TabIndex = 5;
            this.TxtBoxBusqueda.TextChanged += new System.EventHandler(this.TxtBoxBusqueda_TextChanged);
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
            // FrmLibro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnAgregar);
            this.Controls.Add(this.PcbLupa);
            this.Controls.Add(this.ListViewLibros);
            this.Controls.Add(this.LBusqueda);
            this.Controls.Add(this.TxtBoxBusqueda);
            this.Name = "FrmLibro";
            this.Text = "FrmLibro";
            this.Load += new System.EventHandler(this.FrmLibro_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PcbLupa)).EndInit();
            this.ContextMnuOpciones.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnAgregar;
        private System.Windows.Forms.PictureBox PcbLupa;
        private System.Windows.Forms.ListView ListViewLibros;
        private System.Windows.Forms.ColumnHeader Ubicacion;
        private System.Windows.Forms.ColumnHeader Titulo;
        private System.Windows.Forms.ColumnHeader Id;
        private System.Windows.Forms.ColumnHeader Alquilado;
        private System.Windows.Forms.Label LBusqueda;
        private System.Windows.Forms.TextBox TxtBoxBusqueda;
        private System.Windows.Forms.ContextMenuStrip ContextMnuOpciones;
        private System.Windows.Forms.ToolStripMenuItem ContextMnuModificar;
        private System.Windows.Forms.ToolStripMenuItem ContextMnuBorrar;
    }
}