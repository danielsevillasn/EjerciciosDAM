namespace BibliotecaProyectoFinalDI
{
    partial class FrmLibroActualizar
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
            this.LblUbicacion = new System.Windows.Forms.Label();
            this.TxtBoxTitulo = new System.Windows.Forms.TextBox();
            this.RbtnSala = new System.Windows.Forms.RadioButton();
            this.RbtnAlmacen = new System.Windows.Forms.RadioButton();
            this.LblTitulo = new System.Windows.Forms.Label();
            this.BtnAgregar = new System.Windows.Forms.Button();
            this.LblId = new System.Windows.Forms.Label();
            this.TxtBoxId = new System.Windows.Forms.MaskedTextBox();
            this.SuspendLayout();
            // 
            // LblUbicacion
            // 
            this.LblUbicacion.AutoSize = true;
            this.LblUbicacion.Location = new System.Drawing.Point(63, 21);
            this.LblUbicacion.Name = "LblUbicacion";
            this.LblUbicacion.Size = new System.Drawing.Size(55, 13);
            this.LblUbicacion.TabIndex = 0;
            this.LblUbicacion.Text = "Ubicacion";
            // 
            // TxtBoxTitulo
            // 
            this.TxtBoxTitulo.Location = new System.Drawing.Point(328, 83);
            this.TxtBoxTitulo.Name = "TxtBoxTitulo";
            this.TxtBoxTitulo.Size = new System.Drawing.Size(100, 20);
            this.TxtBoxTitulo.TabIndex = 1;
            // 
            // RbtnSala
            // 
            this.RbtnSala.AutoSize = true;
            this.RbtnSala.Location = new System.Drawing.Point(40, 54);
            this.RbtnSala.Name = "RbtnSala";
            this.RbtnSala.Size = new System.Drawing.Size(46, 17);
            this.RbtnSala.TabIndex = 2;
            this.RbtnSala.TabStop = true;
            this.RbtnSala.Text = "Sala";
            this.RbtnSala.UseVisualStyleBackColor = true;
            // 
            // RbtnAlmacen
            // 
            this.RbtnAlmacen.AutoSize = true;
            this.RbtnAlmacen.Location = new System.Drawing.Point(40, 86);
            this.RbtnAlmacen.Name = "RbtnAlmacen";
            this.RbtnAlmacen.Size = new System.Drawing.Size(66, 17);
            this.RbtnAlmacen.TabIndex = 3;
            this.RbtnAlmacen.TabStop = true;
            this.RbtnAlmacen.Text = "Almacen";
            this.RbtnAlmacen.UseVisualStyleBackColor = true;
            // 
            // LblTitulo
            // 
            this.LblTitulo.AutoSize = true;
            this.LblTitulo.Location = new System.Drawing.Point(277, 90);
            this.LblTitulo.Name = "LblTitulo";
            this.LblTitulo.Size = new System.Drawing.Size(35, 13);
            this.LblTitulo.TabIndex = 4;
            this.LblTitulo.Text = "Título";
            // 
            // BtnAgregar
            // 
            this.BtnAgregar.Location = new System.Drawing.Point(280, 177);
            this.BtnAgregar.Name = "BtnAgregar";
            this.BtnAgregar.Size = new System.Drawing.Size(61, 37);
            this.BtnAgregar.TabIndex = 6;
            this.BtnAgregar.Text = "+";
            this.BtnAgregar.UseVisualStyleBackColor = true;
            this.BtnAgregar.Click += new System.EventHandler(this.BtnAgregar_Click);
            // 
            // LblId
            // 
            this.LblId.AutoSize = true;
            this.LblId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblId.Location = new System.Drawing.Point(37, 177);
            this.LblId.Name = "LblId";
            this.LblId.Size = new System.Drawing.Size(32, 13);
            this.LblId.TabIndex = 5;
            this.LblId.Text = "ID : ";
            // 
            // TxtBoxId
            // 
            this.TxtBoxId.Location = new System.Drawing.Point(75, 174);
            this.TxtBoxId.Mask = "99999";
            this.TxtBoxId.Name = "TxtBoxId";
            this.TxtBoxId.Size = new System.Drawing.Size(100, 20);
            this.TxtBoxId.TabIndex = 7;
            this.TxtBoxId.ValidatingType = typeof(int);
            // 
            // FrmLibroActualizar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(485, 256);
            this.Controls.Add(this.TxtBoxId);
            this.Controls.Add(this.BtnAgregar);
            this.Controls.Add(this.LblId);
            this.Controls.Add(this.LblTitulo);
            this.Controls.Add(this.RbtnAlmacen);
            this.Controls.Add(this.RbtnSala);
            this.Controls.Add(this.TxtBoxTitulo);
            this.Controls.Add(this.LblUbicacion);
            this.Name = "FrmLibroActualizar";
            this.Text = "FrmLibroActualizar";
            this.Load += new System.EventHandler(this.FrmLibroActualizar_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblUbicacion;
        private System.Windows.Forms.TextBox TxtBoxTitulo;
        private System.Windows.Forms.RadioButton RbtnSala;
        private System.Windows.Forms.RadioButton RbtnAlmacen;
        private System.Windows.Forms.Label LblTitulo;
        private System.Windows.Forms.Button BtnAgregar;
        private System.Windows.Forms.Label LblId;
        private System.Windows.Forms.MaskedTextBox TxtBoxId;
    }
}