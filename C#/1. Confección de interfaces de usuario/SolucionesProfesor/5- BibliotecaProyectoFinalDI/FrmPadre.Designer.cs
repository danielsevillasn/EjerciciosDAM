namespace BibliotecaProyectoFinalDI
{
    partial class FrmPadre
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPadre));
            this.ToolStripMenu = new System.Windows.Forms.ToolStrip();
            this.ToolStripMenuUsuario = new System.Windows.Forms.ToolStripButton();
            this.ToolStripMenuLibro = new System.Windows.Forms.ToolStripButton();
            this.ToolStripMenuMovimiento = new System.Windows.Forms.ToolStripButton();
            this.ToolStripMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // ToolStripMenu
            // 
            this.ToolStripMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuUsuario,
            this.ToolStripMenuLibro,
            this.ToolStripMenuMovimiento});
            this.ToolStripMenu.Location = new System.Drawing.Point(0, 0);
            this.ToolStripMenu.Name = "ToolStripMenu";
            this.ToolStripMenu.Size = new System.Drawing.Size(800, 38);
            this.ToolStripMenu.TabIndex = 0;
            this.ToolStripMenu.Text = "toolStrip1";
            // 
            // ToolStripMenuUsuario
            // 
            this.ToolStripMenuUsuario.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripMenuUsuario.Image")));
            this.ToolStripMenuUsuario.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ToolStripMenuUsuario.Name = "ToolStripMenuUsuario";
            this.ToolStripMenuUsuario.Size = new System.Drawing.Size(56, 35);
            this.ToolStripMenuUsuario.Text = "Usuarios";
            this.ToolStripMenuUsuario.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ToolStripMenuUsuario.Click += new System.EventHandler(this.ToolStripMenuUsuario_Click);
            // 
            // ToolStripMenuLibro
            // 
            this.ToolStripMenuLibro.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripMenuLibro.Image")));
            this.ToolStripMenuLibro.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ToolStripMenuLibro.Name = "ToolStripMenuLibro";
            this.ToolStripMenuLibro.Size = new System.Drawing.Size(43, 35);
            this.ToolStripMenuLibro.Text = "Libros";
            this.ToolStripMenuLibro.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ToolStripMenuLibro.Click += new System.EventHandler(this.ToolStripMenuLibro_Click);
            // 
            // ToolStripMenuMovimiento
            // 
            this.ToolStripMenuMovimiento.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripMenuMovimiento.Image")));
            this.ToolStripMenuMovimiento.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ToolStripMenuMovimiento.Name = "ToolStripMenuMovimiento";
            this.ToolStripMenuMovimiento.Size = new System.Drawing.Size(81, 35);
            this.ToolStripMenuMovimiento.Text = "Movimientos";
            this.ToolStripMenuMovimiento.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ToolStripMenuMovimiento.Click += new System.EventHandler(this.ToolStripMenuMovimiento_Click);
            // 
            // FrmPadre
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ToolStripMenu);
            this.Name = "FrmPadre";
            this.Text = "FrmPadre";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmPadre_FormClosing);
            this.Load += new System.EventHandler(this.FrmPadre_Load);
            this.ToolStripMenu.ResumeLayout(false);
            this.ToolStripMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip ToolStripMenu;
        private System.Windows.Forms.ToolStripButton ToolStripMenuUsuario;
        private System.Windows.Forms.ToolStripButton ToolStripMenuLibro;
        private System.Windows.Forms.ToolStripButton ToolStripMenuMovimiento;
    }
}

