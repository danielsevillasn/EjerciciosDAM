namespace ExamenAylenBien
{
    partial class FrmAltaTarea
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
            lblMain = new Label();
            lblTarea = new Label();
            lblAsignado = new Label();
            lblFecha = new Label();
            lblEstado = new Label();
            rtxTarea = new RichTextBox();
            rtxAsignado = new RichTextBox();
            rtxFecha = new RichTextBox();
            rtxEstado = new RichTextBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblMain
            // 
            lblMain.AutoSize = true;
            lblMain.Font = new Font("Segoe UI", 18F);
            lblMain.Location = new Point(32, 42);
            lblMain.Name = "lblMain";
            lblMain.Size = new Size(502, 48);
            lblMain.TabIndex = 1;
            lblMain.Text = "Introduce los datos de la tarea";
            // 
            // lblTarea
            // 
            lblTarea.AutoSize = true;
            lblTarea.Font = new Font("Segoe UI", 12F);
            lblTarea.Location = new Point(46, 134);
            lblTarea.Name = "lblTarea";
            lblTarea.Size = new Size(81, 32);
            lblTarea.TabIndex = 2;
            lblTarea.Text = "Tarea: ";
            // 
            // lblAsignado
            // 
            lblAsignado.AutoSize = true;
            lblAsignado.Font = new Font("Segoe UI", 12F);
            lblAsignado.Location = new Point(46, 187);
            lblAsignado.Name = "lblAsignado";
            lblAsignado.Size = new Size(144, 32);
            lblAsignado.TabIndex = 2;
            lblAsignado.Text = "Asignado a: ";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 12F);
            lblFecha.Location = new Point(46, 241);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(148, 32);
            lblFecha.TabIndex = 2;
            lblFecha.Text = "Fecha Límite";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 12F);
            lblEstado.Location = new Point(46, 297);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(96, 32);
            lblEstado.TabIndex = 2;
            lblEstado.Text = "Estado: ";
            // 
            // rtxTarea
            // 
            rtxTarea.Location = new Point(255, 133);
            rtxTarea.Name = "rtxTarea";
            rtxTarea.Size = new Size(363, 33);
            rtxTarea.TabIndex = 3;
            rtxTarea.Text = "";
            // 
            // rtxAsignado
            // 
            rtxAsignado.Location = new Point(255, 186);
            rtxAsignado.Name = "rtxAsignado";
            rtxAsignado.Size = new Size(363, 33);
            rtxAsignado.TabIndex = 3;
            rtxAsignado.Text = "";
            // 
            // rtxFecha
            // 
            rtxFecha.Location = new Point(255, 240);
            rtxFecha.Name = "rtxFecha";
            rtxFecha.Size = new Size(363, 33);
            rtxFecha.TabIndex = 3;
            rtxFecha.Text = "";
            // 
            // rtxEstado
            // 
            rtxEstado.Location = new Point(255, 296);
            rtxEstado.Name = "rtxEstado";
            rtxEstado.Size = new Size(363, 33);
            rtxEstado.TabIndex = 3;
            rtxEstado.Text = "";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(564, 437);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(112, 34);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(446, 437);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(112, 34);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmAltaTarea
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(715, 496);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(rtxEstado);
            Controls.Add(rtxFecha);
            Controls.Add(rtxAsignado);
            Controls.Add(rtxTarea);
            Controls.Add(lblEstado);
            Controls.Add(lblFecha);
            Controls.Add(lblAsignado);
            Controls.Add(lblTarea);
            Controls.Add(lblMain);
            Name = "FrmAltaTarea";
            Text = "Nueva Tarea";
            Load += FrmAltaTarea_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMain;
        private Label lblTarea;
        private Label lblAsignado;
        private Label lblFecha;
        private Label lblEstado;
        private RichTextBox rtxTarea;
        private RichTextBox rtxAsignado;
        private RichTextBox rtxFecha;
        private RichTextBox rtxEstado;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}