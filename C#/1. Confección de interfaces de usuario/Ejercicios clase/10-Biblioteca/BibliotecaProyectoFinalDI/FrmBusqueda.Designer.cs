namespace BibliotecaProyectoFinalDI
{
    partial class FrmBusqueda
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
            this.LvMovimientos = new System.Windows.Forms.ListView();
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ContextMnuOpciones = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ContextMnuFecha = new System.Windows.Forms.ToolStripMenuItem();
            this.ContextMnuOpciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // LvMovimientos
            // 
            this.LvMovimientos.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader5,
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader4});
            this.LvMovimientos.Location = new System.Drawing.Point(32, 63);
            this.LvMovimientos.Name = "LvMovimientos";
            this.LvMovimientos.Size = new System.Drawing.Size(723, 351);
            this.LvMovimientos.TabIndex = 0;
            this.LvMovimientos.UseCompatibleStateImageBehavior = false;
            this.LvMovimientos.View = System.Windows.Forms.View.Details;
            this.LvMovimientos.MouseClick += new System.Windows.Forms.MouseEventHandler(this.LvMovimientos_MouseClick);
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Id libro";
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Nombre";
            this.columnHeader1.Width = 121;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Titulo";
            this.columnHeader2.Width = 179;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Fecha de Entrega";
            this.columnHeader4.Width = 242;
            // 
            // ContextMnuOpciones
            // 
            this.ContextMnuOpciones.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ContextMnuFecha});
            this.ContextMnuOpciones.Name = "ContextMnuOpciones";
            this.ContextMnuOpciones.Size = new System.Drawing.Size(158, 26);
            // 
            // ContextMnuFecha
            // 
            this.ContextMnuFecha.Name = "ContextMnuFecha";
            this.ContextMnuFecha.Size = new System.Drawing.Size(157, 22);
            this.ContextMnuFecha.Text = "Modificar fecha";
            this.ContextMnuFecha.Click += new System.EventHandler(this.ContextMnuFecha_Click);
            // 
            // FrmBusqueda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LvMovimientos);
            this.Name = "FrmBusqueda";
            this.Text = "FrmBusqueda";
            this.Load += new System.EventHandler(this.FrmBusqueda_Load);
            this.ContextMnuOpciones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView LvMovimientos;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ContextMenuStrip ContextMnuOpciones;
        private System.Windows.Forms.ToolStripMenuItem ContextMnuFecha;
    }
}