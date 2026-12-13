namespace BibliotecaProyectoFinalDI
{
    partial class FrmUsuarioActualizar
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
            this.RbtnAlumno = new System.Windows.Forms.RadioButton();
            this.RbtnProfesor = new System.Windows.Forms.RadioButton();
            this.RbtnPas = new System.Windows.Forms.RadioButton();
            this.TxtBoxNombre = new System.Windows.Forms.TextBox();
            this.TxtBoxDepartamento = new System.Windows.Forms.TextBox();
            this.LNombre = new System.Windows.Forms.Label();
            this.LDepartamento = new System.Windows.Forms.Label();
            this.BtnConfirmar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // RbtnAlumno
            // 
            this.RbtnAlumno.AutoSize = true;
            this.RbtnAlumno.Location = new System.Drawing.Point(26, 30);
            this.RbtnAlumno.Name = "RbtnAlumno";
            this.RbtnAlumno.Size = new System.Drawing.Size(60, 17);
            this.RbtnAlumno.TabIndex = 0;
            this.RbtnAlumno.TabStop = true;
            this.RbtnAlumno.Text = "Alumno";
            this.RbtnAlumno.UseVisualStyleBackColor = true;
            // 
            // RbtnProfesor
            // 
            this.RbtnProfesor.AutoSize = true;
            this.RbtnProfesor.Location = new System.Drawing.Point(26, 69);
            this.RbtnProfesor.Name = "RbtnProfesor";
            this.RbtnProfesor.Size = new System.Drawing.Size(64, 17);
            this.RbtnProfesor.TabIndex = 1;
            this.RbtnProfesor.TabStop = true;
            this.RbtnProfesor.Text = "Profesor";
            this.RbtnProfesor.UseVisualStyleBackColor = true;
            // 
            // RbtnPas
            // 
            this.RbtnPas.AutoSize = true;
            this.RbtnPas.Location = new System.Drawing.Point(26, 108);
            this.RbtnPas.Name = "RbtnPas";
            this.RbtnPas.Size = new System.Drawing.Size(43, 17);
            this.RbtnPas.TabIndex = 2;
            this.RbtnPas.TabStop = true;
            this.RbtnPas.Text = "Pas";
            this.RbtnPas.UseVisualStyleBackColor = true;
            // 
            // TxtBoxNombre
            // 
            this.TxtBoxNombre.Location = new System.Drawing.Point(292, 47);
            this.TxtBoxNombre.Multiline = true;
            this.TxtBoxNombre.Name = "TxtBoxNombre";
            this.TxtBoxNombre.Size = new System.Drawing.Size(100, 30);
            this.TxtBoxNombre.TabIndex = 3;
            // 
            // TxtBoxDepartamento
            // 
            this.TxtBoxDepartamento.Location = new System.Drawing.Point(292, 95);
            this.TxtBoxDepartamento.Multiline = true;
            this.TxtBoxDepartamento.Name = "TxtBoxDepartamento";
            this.TxtBoxDepartamento.Size = new System.Drawing.Size(100, 30);
            this.TxtBoxDepartamento.TabIndex = 4;
            // 
            // LNombre
            // 
            this.LNombre.AutoSize = true;
            this.LNombre.Location = new System.Drawing.Point(212, 64);
            this.LNombre.Name = "LNombre";
            this.LNombre.Size = new System.Drawing.Size(44, 13);
            this.LNombre.TabIndex = 5;
            this.LNombre.Text = "Nombre";
            // 
            // LDepartamento
            // 
            this.LDepartamento.AutoSize = true;
            this.LDepartamento.Location = new System.Drawing.Point(212, 110);
            this.LDepartamento.Name = "LDepartamento";
            this.LDepartamento.Size = new System.Drawing.Size(74, 13);
            this.LDepartamento.TabIndex = 6;
            this.LDepartamento.Text = "Departamento";
            // 
            // BtnConfirmar
            // 
            this.BtnConfirmar.Location = new System.Drawing.Point(339, 201);
            this.BtnConfirmar.Name = "BtnConfirmar";
            this.BtnConfirmar.Size = new System.Drawing.Size(53, 43);
            this.BtnConfirmar.TabIndex = 7;
            this.BtnConfirmar.Text = "+";
            this.BtnConfirmar.UseVisualStyleBackColor = true;
            this.BtnConfirmar.Click += new System.EventHandler(this.BtnConfirmar_Click);
            // 
            // FrmUsuarioActualizar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(485, 256);
            this.Controls.Add(this.BtnConfirmar);
            this.Controls.Add(this.LDepartamento);
            this.Controls.Add(this.LNombre);
            this.Controls.Add(this.TxtBoxDepartamento);
            this.Controls.Add(this.TxtBoxNombre);
            this.Controls.Add(this.RbtnPas);
            this.Controls.Add(this.RbtnProfesor);
            this.Controls.Add(this.RbtnAlumno);
            this.Name = "FrmUsuarioActualizar";
            this.Text = "FrmUsuarioActualizar";
            this.Load += new System.EventHandler(this.FrmUsuarioActualizar_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton RbtnAlumno;
        private System.Windows.Forms.RadioButton RbtnProfesor;
        private System.Windows.Forms.RadioButton RbtnPas;
        private System.Windows.Forms.TextBox TxtBoxNombre;
        private System.Windows.Forms.TextBox TxtBoxDepartamento;
        private System.Windows.Forms.Label LNombre;
        private System.Windows.Forms.Label LDepartamento;
        private System.Windows.Forms.Button BtnConfirmar;
    }
}