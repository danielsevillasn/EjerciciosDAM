namespace ExamenAylenBien
{
    partial class FrmPadre
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPadre));
            toolStrip1 = new ToolStrip();
            tspGestor = new ToolStripButton();
            tspOrganizador = new ToolStripDropDownButton();
            tspmCascada = new ToolStripMenuItem();
            tspmMosaicoVertical = new ToolStripMenuItem();
            tspmMosaicoHorizontal = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            tspSalir = new ToolStripButton();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tspGestor, tspOrganizador, toolStripSeparator1, tspSalir });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1562, 58);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // tspGestor
            // 
            tspGestor.Image = (Image)resources.GetObject("tspGestor.Image");
            tspGestor.ImageTransparentColor = Color.Magenta;
            tspGestor.Name = "tspGestor";
            tspGestor.Size = new Size(176, 53);
            tspGestor.Text = "Gestor de Proyectos";
            tspGestor.TextImageRelation = TextImageRelation.ImageAboveText;
            tspGestor.Click += tspGestor_Click;
            // 
            // tspOrganizador
            // 
            tspOrganizador.DropDownItems.AddRange(new ToolStripItem[] { tspmCascada, tspmMosaicoVertical, tspmMosaicoHorizontal });
            tspOrganizador.Image = (Image)resources.GetObject("tspOrganizador.Image");
            tspOrganizador.ImageTransparentColor = Color.Magenta;
            tspOrganizador.Name = "tspOrganizador";
            tspOrganizador.Size = new Size(230, 53);
            tspOrganizador.Text = "Organizador de Ventanas";
            tspOrganizador.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // tspmCascada
            // 
            tspmCascada.Name = "tspmCascada";
            tspmCascada.Size = new Size(270, 34);
            tspmCascada.Text = "Cascada";
            tspmCascada.Click += tspmCascada_Click;
            // 
            // tspmMosaicoVertical
            // 
            tspmMosaicoVertical.Name = "tspmMosaicoVertical";
            tspmMosaicoVertical.Size = new Size(270, 34);
            tspmMosaicoVertical.Text = "Mosaico Vertical";
            tspmMosaicoVertical.Click += tspmMosaicoVertical_Click;
            // 
            // tspmMosaicoHorizontal
            // 
            tspmMosaicoHorizontal.Name = "tspmMosaicoHorizontal";
            tspmMosaicoHorizontal.Size = new Size(270, 34);
            tspmMosaicoHorizontal.Text = "Mosaico Horizontal";
            tspmMosaicoHorizontal.Click += tspmMosaicoHorizontal_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 58);
            // 
            // tspSalir
            // 
            tspSalir.Image = (Image)resources.GetObject("tspSalir.Image");
            tspSalir.ImageTransparentColor = Color.Magenta;
            tspSalir.Name = "tspSalir";
            tspSalir.Size = new Size(49, 53);
            tspSalir.Text = "Salir";
            tspSalir.TextImageRelation = TextImageRelation.ImageAboveText;
            tspSalir.Click += tspSalir_Click;
            // 
            // FrmPadre
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1562, 918);
            Controls.Add(toolStrip1);
            IsMdiContainer = true;
            Name = "FrmPadre";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema Gestor de Proyectos";
            Load += FrmPadre_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton tspGestor;
        private ToolStripDropDownButton tspOrganizador;
        private ToolStripMenuItem tspmCascada;
        private ToolStripMenuItem tspmMosaicoVertical;
        private ToolStripMenuItem tspmMosaicoHorizontal;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton tspSalir;
    }
}
