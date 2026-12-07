namespace BibliotecaProyectoFinalDI
{
    partial class FrmMovimiento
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
            this.RbtNuevo = new System.Windows.Forms.RadioButton();
            this.RbtDevolucion = new System.Windows.Forms.RadioButton();
            this.RbtBusqueda = new System.Windows.Forms.RadioButton();
            this.LblLibros = new System.Windows.Forms.Label();
            this.GboPrestamo = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.LblUsuarios = new System.Windows.Forms.Label();
            this.LboUsuarios = new System.Windows.Forms.ListBox();
            this.LboLibros = new System.Windows.Forms.ListBox();
            this.BtnAniadirMovimiento = new System.Windows.Forms.Button();
            this.GboDevolucion = new System.Windows.Forms.GroupBox();
            this.LblLibro = new System.Windows.Forms.Label();
            this.LblPersona = new System.Windows.Forms.Label();
            this.TxtTenedorLibro = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.LboLibrosDevolucion = new System.Windows.Forms.ListBox();
            this.GboPrestamo.SuspendLayout();
            this.GboDevolucion.SuspendLayout();
            this.SuspendLayout();
            // 
            // RbtNuevo
            // 
            this.RbtNuevo.AutoSize = true;
            this.RbtNuevo.Location = new System.Drawing.Point(52, 72);
            this.RbtNuevo.Name = "RbtNuevo";
            this.RbtNuevo.Size = new System.Drawing.Size(57, 17);
            this.RbtNuevo.TabIndex = 0;
            this.RbtNuevo.TabStop = true;
            this.RbtNuevo.Text = "Nuevo";
            this.RbtNuevo.UseVisualStyleBackColor = true;
            this.RbtNuevo.CheckedChanged += new System.EventHandler(this.RbtNuevo_CheckedChanged);
            // 
            // RbtDevolucion
            // 
            this.RbtDevolucion.AutoSize = true;
            this.RbtDevolucion.Location = new System.Drawing.Point(52, 113);
            this.RbtDevolucion.Name = "RbtDevolucion";
            this.RbtDevolucion.Size = new System.Drawing.Size(79, 17);
            this.RbtDevolucion.TabIndex = 1;
            this.RbtDevolucion.TabStop = true;
            this.RbtDevolucion.Text = "Devolucion";
            this.RbtDevolucion.UseVisualStyleBackColor = true;
            this.RbtDevolucion.CheckedChanged += new System.EventHandler(this.RbtDevolucion_CheckedChanged);
            // 
            // RbtBusqueda
            // 
            this.RbtBusqueda.AutoSize = true;
            this.RbtBusqueda.Location = new System.Drawing.Point(52, 153);
            this.RbtBusqueda.Name = "RbtBusqueda";
            this.RbtBusqueda.Size = new System.Drawing.Size(73, 17);
            this.RbtBusqueda.TabIndex = 2;
            this.RbtBusqueda.TabStop = true;
            this.RbtBusqueda.Text = "Búsqueda";
            this.RbtBusqueda.UseVisualStyleBackColor = true;
            this.RbtBusqueda.CheckedChanged += new System.EventHandler(this.RbtBusqueda_CheckedChanged);
            // 
            // LblLibros
            // 
            this.LblLibros.AutoSize = true;
            this.LblLibros.Location = new System.Drawing.Point(332, 56);
            this.LblLibros.Name = "LblLibros";
            this.LblLibros.Size = new System.Drawing.Size(35, 13);
            this.LblLibros.TabIndex = 4;
            this.LblLibros.Text = "Libros";
            // 
            // GboPrestamo
            // 
            this.GboPrestamo.Controls.Add(this.label1);
            this.GboPrestamo.Controls.Add(this.LblUsuarios);
            this.GboPrestamo.Controls.Add(this.LboUsuarios);
            this.GboPrestamo.Controls.Add(this.LboLibros);
            this.GboPrestamo.Location = new System.Drawing.Point(246, 33);
            this.GboPrestamo.Name = "GboPrestamo";
            this.GboPrestamo.Size = new System.Drawing.Size(522, 372);
            this.GboPrestamo.TabIndex = 8;
            this.GboPrestamo.TabStop = false;
            this.GboPrestamo.Text = "Prestamo";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(44, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "Libros";
            // 
            // LblUsuarios
            // 
            this.LblUsuarios.AutoSize = true;
            this.LblUsuarios.Location = new System.Drawing.Point(284, 26);
            this.LblUsuarios.Name = "LblUsuarios";
            this.LblUsuarios.Size = new System.Drawing.Size(48, 13);
            this.LblUsuarios.TabIndex = 10;
            this.LblUsuarios.Text = "Usuarios";
            // 
            // LboUsuarios
            // 
            this.LboUsuarios.FormattingEnabled = true;
            this.LboUsuarios.Location = new System.Drawing.Point(287, 42);
            this.LboUsuarios.Name = "LboUsuarios";
            this.LboUsuarios.Size = new System.Drawing.Size(188, 251);
            this.LboUsuarios.TabIndex = 9;
            // 
            // LboLibros
            // 
            this.LboLibros.FormattingEnabled = true;
            this.LboLibros.Location = new System.Drawing.Point(44, 42);
            this.LboLibros.Name = "LboLibros";
            this.LboLibros.Size = new System.Drawing.Size(188, 251);
            this.LboLibros.TabIndex = 8;
            // 
            // BtnAniadirMovimiento
            // 
            this.BtnAniadirMovimiento.Location = new System.Drawing.Point(723, 411);
            this.BtnAniadirMovimiento.Name = "BtnAniadirMovimiento";
            this.BtnAniadirMovimiento.Size = new System.Drawing.Size(45, 36);
            this.BtnAniadirMovimiento.TabIndex = 11;
            this.BtnAniadirMovimiento.Text = "+";
            this.BtnAniadirMovimiento.UseVisualStyleBackColor = true;
            this.BtnAniadirMovimiento.Click += new System.EventHandler(this.BtnAniadirMovimiento_Click);
            // 
            // GboDevolucion
            // 
            this.GboDevolucion.Controls.Add(this.LblLibro);
            this.GboDevolucion.Controls.Add(this.LblPersona);
            this.GboDevolucion.Controls.Add(this.TxtTenedorLibro);
            this.GboDevolucion.Controls.Add(this.label2);
            this.GboDevolucion.Controls.Add(this.LboLibrosDevolucion);
            this.GboDevolucion.Location = new System.Drawing.Point(252, 30);
            this.GboDevolucion.Name = "GboDevolucion";
            this.GboDevolucion.Size = new System.Drawing.Size(516, 375);
            this.GboDevolucion.TabIndex = 9;
            this.GboDevolucion.TabStop = false;
            this.GboDevolucion.Text = "Devolucion";
            // 
            // LblLibro
            // 
            this.LblLibro.AutoSize = true;
            this.LblLibro.Location = new System.Drawing.Point(24, 26);
            this.LblLibro.Name = "LblLibro";
            this.LblLibro.Size = new System.Drawing.Size(35, 13);
            this.LblLibro.TabIndex = 10;
            this.LblLibro.Text = "Libros";
            // 
            // LblPersona
            // 
            this.LblPersona.AutoSize = true;
            this.LblPersona.Location = new System.Drawing.Point(294, 123);
            this.LblPersona.Name = "LblPersona";
            this.LblPersona.Size = new System.Drawing.Size(86, 13);
            this.LblPersona.TabIndex = 8;
            this.LblPersona.Text = "Tenedor del libro";
            // 
            // TxtTenedorLibro
            // 
            this.TxtTenedorLibro.Location = new System.Drawing.Point(297, 154);
            this.TxtTenedorLibro.Name = "TxtTenedorLibro";
            this.TxtTenedorLibro.ReadOnly = true;
            this.TxtTenedorLibro.Size = new System.Drawing.Size(185, 20);
            this.TxtTenedorLibro.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(-64, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Libros";
            // 
            // LboLibrosDevolucion
            // 
            this.LboLibrosDevolucion.FormattingEnabled = true;
            this.LboLibrosDevolucion.Location = new System.Drawing.Point(24, 45);
            this.LboLibrosDevolucion.Name = "LboLibrosDevolucion";
            this.LboLibrosDevolucion.Size = new System.Drawing.Size(251, 251);
            this.LboLibrosDevolucion.TabIndex = 5;
            this.LboLibrosDevolucion.SelectedIndexChanged += new System.EventHandler(this.LboLibrosDevolucion_SelectedIndexChanged);
            // 
            // FrmMovimiento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.GboDevolucion);
            this.Controls.Add(this.BtnAniadirMovimiento);
            this.Controls.Add(this.GboPrestamo);
            this.Controls.Add(this.LblLibros);
            this.Controls.Add(this.RbtBusqueda);
            this.Controls.Add(this.RbtDevolucion);
            this.Controls.Add(this.RbtNuevo);
            this.Name = "FrmMovimiento";
            this.Text = "FrmMovimiento";
            this.Load += new System.EventHandler(this.FrmMovimiento_Load);
            this.GboPrestamo.ResumeLayout(false);
            this.GboPrestamo.PerformLayout();
            this.GboDevolucion.ResumeLayout(false);
            this.GboDevolucion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton RbtNuevo;
        private System.Windows.Forms.RadioButton RbtDevolucion;
        private System.Windows.Forms.RadioButton RbtBusqueda;
        private System.Windows.Forms.Label LblLibros;
        private System.Windows.Forms.GroupBox GboPrestamo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnAniadirMovimiento;
        private System.Windows.Forms.Label LblUsuarios;
        private System.Windows.Forms.ListBox LboUsuarios;
        private System.Windows.Forms.ListBox LboLibros;
        private System.Windows.Forms.GroupBox GboDevolucion;
        private System.Windows.Forms.Label LblLibro;
        private System.Windows.Forms.Label LblPersona;
        private System.Windows.Forms.TextBox TxtTenedorLibro;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox LboLibrosDevolucion;
    }
}