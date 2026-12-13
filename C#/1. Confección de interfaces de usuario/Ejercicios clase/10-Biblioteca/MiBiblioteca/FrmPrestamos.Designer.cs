namespace MiBiblioteca
{
    partial class FrmPrestamos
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
            this.grpPrestamo = new System.Windows.Forms.GroupBox();
            this.lblInfoPrestamo = new System.Windows.Forms.Label();
            this.btnPrestar = new System.Windows.Forms.Button();
            this.cmbLibrosDisponibles = new System.Windows.Forms.ComboBox();
            this.lblLibroDisp = new System.Windows.Forms.Label();
            this.cmbUsuarios = new System.Windows.Forms.ComboBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.grpDevolucion = new System.Windows.Forms.GroupBox();
            this.lblInfoDevolucion = new System.Windows.Forms.Label();
            this.btnDevolver = new System.Windows.Forms.Button();
            this.cmbLibrosPrestados = new System.Windows.Forms.ComboBox();
            this.lblLibroPrestado = new System.Windows.Forms.Label();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.grpPrestamo.SuspendLayout();
            this.grpDevolucion.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPrestamo
            // 
            this.grpPrestamo.Controls.Add(this.lblInfoPrestamo);
            this.grpPrestamo.Controls.Add(this.btnPrestar);
            this.grpPrestamo.Controls.Add(this.cmbLibrosDisponibles);
            this.grpPrestamo.Controls.Add(this.lblLibroDisp);
            this.grpPrestamo.Controls.Add(this.cmbUsuarios);
            this.grpPrestamo.Controls.Add(this.lblUsuario);
            this.grpPrestamo.Location = new System.Drawing.Point(18, 16);
            this.grpPrestamo.Name = "grpPrestamo";
            this.grpPrestamo.Size = new System.Drawing.Size(440, 260);
            this.grpPrestamo.TabIndex = 0;
            this.grpPrestamo.TabStop = false;
            this.grpPrestamo.Text = "Realizar Préstamo";
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(18, 32);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(52, 15);
            this.lblUsuario.TabIndex = 0;
            this.lblUsuario.Text = "Usuario:";
            // 
            // cmbUsuarios
            // 
            this.cmbUsuarios.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.helpProvider1.SetHelpString(this.cmbUsuarios, "Selecciona el usuario que solicita el préstamo. Si está sancionado no podrá sacar libros.");
            this.cmbUsuarios.Location = new System.Drawing.Point(18, 52);
            this.cmbUsuarios.Name = "cmbUsuarios";
            this.helpProvider1.SetShowHelp(this.cmbUsuarios, true);
            this.cmbUsuarios.Size = new System.Drawing.Size(400, 23);
            this.cmbUsuarios.TabIndex = 1;
            this.cmbUsuarios.SelectedIndexChanged += new System.EventHandler(this.ActualizarPreviewPrestamo);
            // 
            // lblLibroDisp
            // 
            this.lblLibroDisp.AutoSize = true;
            this.lblLibroDisp.Location = new System.Drawing.Point(18, 92);
            this.lblLibroDisp.Name = "lblLibroDisp";
            this.lblLibroDisp.Size = new System.Drawing.Size(99, 15);
            this.lblLibroDisp.TabIndex = 2;
            this.lblLibroDisp.Text = "Libro disponible:";
            // 
            // cmbLibrosDisponibles
            // 
            this.cmbLibrosDisponibles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.helpProvider1.SetHelpString(this.cmbLibrosDisponibles, "Solo aparecen libros que no están prestados actualmente.");
            this.cmbLibrosDisponibles.Location = new System.Drawing.Point(18, 112);
            this.cmbLibrosDisponibles.Name = "cmbLibrosDisponibles";
            this.helpProvider1.SetShowHelp(this.cmbLibrosDisponibles, true);
            this.cmbLibrosDisponibles.Size = new System.Drawing.Size(400, 23);
            this.cmbLibrosDisponibles.TabIndex = 3;
            this.cmbLibrosDisponibles.SelectedIndexChanged += new System.EventHandler(this.ActualizarPreviewPrestamo);
            // 
            // lblInfoPrestamo
            // 
            this.lblInfoPrestamo.Location = new System.Drawing.Point(18, 150);
            this.lblInfoPrestamo.Name = "lblInfoPrestamo";
            this.lblInfoPrestamo.Size = new System.Drawing.Size(400, 44);
            this.lblInfoPrestamo.TabIndex = 4;
            this.lblInfoPrestamo.Text = "Selecciona un usuario y un libro disponible.";
            // 
            // btnPrestar
            // 
            this.btnPrestar.Location = new System.Drawing.Point(18, 204);
            this.btnPrestar.Name = "btnPrestar";
            this.btnPrestar.Size = new System.Drawing.Size(160, 36);
            this.btnPrestar.TabIndex = 5;
            this.btnPrestar.Text = "Confirmar Préstamo";
            this.btnPrestar.UseVisualStyleBackColor = true;
            this.btnPrestar.Click += new System.EventHandler(this.btnPrestar_Click);
            // 
            // grpDevolucion
            // 
            this.grpDevolucion.Controls.Add(this.lblInfoDevolucion);
            this.grpDevolucion.Controls.Add(this.btnDevolver);
            this.grpDevolucion.Controls.Add(this.cmbLibrosPrestados);
            this.grpDevolucion.Controls.Add(this.lblLibroPrestado);
            this.grpDevolucion.Location = new System.Drawing.Point(476, 16);
            this.grpDevolucion.Name = "grpDevolucion";
            this.grpDevolucion.Size = new System.Drawing.Size(400, 260);
            this.grpDevolucion.TabIndex = 1;
            this.grpDevolucion.TabStop = false;
            this.grpDevolucion.Text = "Realizar Devolución";
            // 
            // lblLibroPrestado
            // 
            this.lblLibroPrestado.AutoSize = true;
            this.lblLibroPrestado.Location = new System.Drawing.Point(18, 32);
            this.lblLibroPrestado.Name = "lblLibroPrestado";
            this.lblLibroPrestado.Size = new System.Drawing.Size(90, 15);
            this.lblLibroPrestado.TabIndex = 0;
            this.lblLibroPrestado.Text = "Libro prestado:";
            // 
            // cmbLibrosPrestados
            // 
            this.cmbLibrosPrestados.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.helpProvider1.SetHelpString(this.cmbLibrosPrestados, "Selecciona un libro prestado para registrar su devolución y comprobar si hay retraso.");
            this.cmbLibrosPrestados.Location = new System.Drawing.Point(18, 52);
            this.cmbLibrosPrestados.Name = "cmbLibrosPrestados";
            this.helpProvider1.SetShowHelp(this.cmbLibrosPrestados, true);
            this.cmbLibrosPrestados.Size = new System.Drawing.Size(362, 23);
            this.cmbLibrosPrestados.TabIndex = 1;
            this.cmbLibrosPrestados.SelectedIndexChanged += new System.EventHandler(this.cmbLibrosPrestados_SelectedIndexChanged);
            // 
            // lblInfoDevolucion
            // 
            this.lblInfoDevolucion.Location = new System.Drawing.Point(18, 92);
            this.lblInfoDevolucion.Name = "lblInfoDevolucion";
            this.lblInfoDevolucion.Size = new System.Drawing.Size(362, 95);
            this.lblInfoDevolucion.TabIndex = 2;
            this.lblInfoDevolucion.Text = "Selecciona un libro prestado para ver sus datos.";
            // 
            // btnDevolver
            // 
            this.btnDevolver.Location = new System.Drawing.Point(18, 204);
            this.btnDevolver.Name = "btnDevolver";
            this.btnDevolver.Size = new System.Drawing.Size(160, 36);
            this.btnDevolver.TabIndex = 3;
            this.btnDevolver.Text = "Confirmar Devolución";
            this.btnDevolver.UseVisualStyleBackColor = true;
            this.btnDevolver.Click += new System.EventHandler(this.btnDevolver_Click);
            // 
            // FrmPrestamos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(894, 296);
            this.Controls.Add(this.grpDevolucion);
            this.Controls.Add(this.grpPrestamo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmPrestamos";
            this.Text = "Préstamos y Devoluciones";
            this.Load += new System.EventHandler(this.FrmPrestamos_Load);
            this.grpPrestamo.ResumeLayout(false);
            this.grpPrestamo.PerformLayout();
            this.grpDevolucion.ResumeLayout(false);
            this.grpDevolucion.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpPrestamo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.ComboBox cmbUsuarios;
        private System.Windows.Forms.Label lblLibroDisp;
        private System.Windows.Forms.ComboBox cmbLibrosDisponibles;
        private System.Windows.Forms.Label lblInfoPrestamo;
        private System.Windows.Forms.Button btnPrestar;
        private System.Windows.Forms.GroupBox grpDevolucion;
        private System.Windows.Forms.Label lblLibroPrestado;
        private System.Windows.Forms.ComboBox cmbLibrosPrestados;
        private System.Windows.Forms.Label lblInfoDevolucion;
        private System.Windows.Forms.Button btnDevolver;
        private System.Windows.Forms.HelpProvider helpProvider1;
    }
}
