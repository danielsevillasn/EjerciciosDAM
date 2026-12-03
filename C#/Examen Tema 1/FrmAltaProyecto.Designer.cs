namespace ExamenAylenBien
{
    partial class FrmAltaProyecto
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
            rtxNombre = new RichTextBox();
            btnCancelar = new Button();
            btnAceptar = new Button();
            SuspendLayout();
            // 
            // lblMain
            // 
            lblMain.AutoSize = true;
            lblMain.Font = new Font("Segoe UI", 18F);
            lblMain.Location = new Point(154, 45);
            lblMain.Name = "lblMain";
            lblMain.Size = new Size(556, 48);
            lblMain.TabIndex = 0;
            lblMain.Text = "Introduce el nombre del proyecto";
            // 
            // rtxNombre
            // 
            rtxNombre.Location = new Point(55, 116);
            rtxNombre.Name = "rtxNombre";
            rtxNombre.Size = new Size(715, 58);
            rtxNombre.TabIndex = 1;
            rtxNombre.Text = "";
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(526, 180);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(112, 34);
            btnCancelar.TabIndex = 2;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(658, 180);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(112, 34);
            btnAceptar.TabIndex = 2;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // FrmAltaProyecto
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(909, 244);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(rtxNombre);
            Controls.Add(lblMain);
            Name = "FrmAltaProyecto";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FrmAltaProyecto";
            Load += FrmAltaProyecto_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMain;
        private RichTextBox rtxNombre;
        private Button btnCancelar;
        private Button btnAceptar;
    }
}