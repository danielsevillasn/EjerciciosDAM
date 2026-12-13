namespace Arkanoid
{
    partial class Arkanoid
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

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Arkanoid));
            this.pcbPelota = new System.Windows.Forms.PictureBox();
            this.timerDireccionBola = new System.Windows.Forms.Timer(this.components);
            this.pcbBarra = new System.Windows.Forms.PictureBox();
            this.pnlHud = new System.Windows.Forms.Panel();
            this.lblNivel = new System.Windows.Forms.Label();
            this.pcbVida1 = new System.Windows.Forms.PictureBox();
            this.pcbVida2 = new System.Windows.Forms.PictureBox();
            this.pcbVida3 = new System.Windows.Forms.PictureBox();
            this.lblPuntos = new System.Windows.Forms.Label();
            this.pcbIconoBala = new System.Windows.Forms.PictureBox();
            this.lblDisparos = new System.Windows.Forms.Label();
            this.pcbDisparo = new System.Windows.Forms.PictureBox();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblResumenTitulo = new System.Windows.Forms.Label();
            this.lblResumenDatos = new System.Windows.Forms.Label();
            this.btnJugarDeNuevo = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pcbPelota)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbBarra)).BeginInit();
            this.pnlHud.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbVida1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbVida2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbVida3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbIconoBala)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbDisparo)).BeginInit();
            this.pnlResumen.SuspendLayout();
            this.SuspendLayout();
            // 
            // pcbPelota
            // 
            this.pcbPelota.BackColor = System.Drawing.Color.Transparent;
            this.pcbPelota.Image = ((System.Drawing.Image)(resources.GetObject("pcbPelota.Image")));
            this.pcbPelota.Location = new System.Drawing.Point(209, 538);
            this.pcbPelota.Name = "pcbPelota";
            this.pcbPelota.Size = new System.Drawing.Size(22, 22);
            this.pcbPelota.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbPelota.TabIndex = 0;
            this.pcbPelota.TabStop = false;
            // 
            // timerDireccionBola
            // 
            this.timerDireccionBola.Enabled = true;
            this.timerDireccionBola.Interval = 16;
            this.timerDireccionBola.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pcbBarra
            // 
            this.pcbBarra.BackColor = System.Drawing.Color.Transparent;
            this.pcbBarra.Image = ((System.Drawing.Image)(resources.GetObject("pcbBarra.Image")));
            this.pcbBarra.Location = new System.Drawing.Point(162, 560);
            this.pcbBarra.Name = "pcbBarra";
            this.pcbBarra.Size = new System.Drawing.Size(116, 22);
            this.pcbBarra.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbBarra.TabIndex = 1;
            this.pcbBarra.TabStop = false;
            // 
            // pnlHud
            // 
            this.pnlHud.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(56)))));
            this.pnlHud.Controls.Add(this.lblNivel);
            this.pnlHud.Controls.Add(this.pcbVida1);
            this.pnlHud.Controls.Add(this.pcbVida2);
            this.pnlHud.Controls.Add(this.pcbVida3);
            this.pnlHud.Controls.Add(this.lblPuntos);
            this.pnlHud.Controls.Add(this.pcbIconoBala);
            this.pnlHud.Controls.Add(this.lblDisparos);
            this.pnlHud.Location = new System.Drawing.Point(0, 0);
            this.pnlHud.Name = "pnlHud";
            this.pnlHud.Size = new System.Drawing.Size(440, 52);
            this.pnlHud.TabIndex = 2;
            // 
            // lblNivel
            // 
            this.lblNivel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNivel.ForeColor = System.Drawing.Color.Gold;
            this.lblNivel.Location = new System.Drawing.Point(105, 14);
            this.lblNivel.Name = "lblNivel";
            this.lblNivel.Size = new System.Drawing.Size(95, 24);
            this.lblNivel.TabIndex = 36;
            this.lblNivel.Text = "Nivel 1/3";
            this.lblNivel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pcbVida1
            // 
            this.pcbVida1.BackColor = System.Drawing.Color.Transparent;
            this.pcbVida1.Image = ((System.Drawing.Image)(resources.GetObject("pcbVida1.Image")));
            this.pcbVida1.Location = new System.Drawing.Point(12, 14);
            this.pcbVida1.Name = "pcbVida1";
            this.pcbVida1.Size = new System.Drawing.Size(24, 24);
            this.pcbVida1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbVida1.TabIndex = 30;
            this.pcbVida1.TabStop = false;
            // 
            // pcbVida2
            // 
            this.pcbVida2.BackColor = System.Drawing.Color.Transparent;
            this.pcbVida2.Image = ((System.Drawing.Image)(resources.GetObject("pcbVida2.Image")));
            this.pcbVida2.Location = new System.Drawing.Point(40, 14);
            this.pcbVida2.Name = "pcbVida2";
            this.pcbVida2.Size = new System.Drawing.Size(24, 24);
            this.pcbVida2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbVida2.TabIndex = 31;
            this.pcbVida2.TabStop = false;
            // 
            // pcbVida3
            // 
            this.pcbVida3.BackColor = System.Drawing.Color.Transparent;
            this.pcbVida3.Image = ((System.Drawing.Image)(resources.GetObject("pcbVida3.Image")));
            this.pcbVida3.Location = new System.Drawing.Point(68, 14);
            this.pcbVida3.Name = "pcbVida3";
            this.pcbVida3.Size = new System.Drawing.Size(24, 24);
            this.pcbVida3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbVida3.TabIndex = 32;
            this.pcbVida3.TabStop = false;
            // 
            // lblPuntos
            // 
            this.lblPuntos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPuntos.ForeColor = System.Drawing.Color.White;
            this.lblPuntos.Location = new System.Drawing.Point(205, 14);
            this.lblPuntos.Name = "lblPuntos";
            this.lblPuntos.Size = new System.Drawing.Size(140, 24);
            this.lblPuntos.TabIndex = 33;
            this.lblPuntos.Text = "Puntos: 0";
            this.lblPuntos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pcbIconoBala
            // 
            this.pcbIconoBala.BackColor = System.Drawing.Color.Transparent;
            this.pcbIconoBala.Image = ((System.Drawing.Image)(resources.GetObject("pcbIconoBala.Image")));
            this.pcbIconoBala.Location = new System.Drawing.Point(362, 13);
            this.pcbIconoBala.Name = "pcbIconoBala";
            this.pcbIconoBala.Size = new System.Drawing.Size(14, 24);
            this.pcbIconoBala.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbIconoBala.TabIndex = 34;
            this.pcbIconoBala.TabStop = false;
            // 
            // lblDisparos
            // 
            this.lblDisparos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDisparos.ForeColor = System.Drawing.Color.Cyan;
            this.lblDisparos.Location = new System.Drawing.Point(380, 14);
            this.lblDisparos.Name = "lblDisparos";
            this.lblDisparos.Size = new System.Drawing.Size(48, 24);
            this.lblDisparos.TabIndex = 35;
            this.lblDisparos.Text = "x3";
            this.lblDisparos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pcbDisparo
            // 
            this.pcbDisparo.BackColor = System.Drawing.Color.Transparent;
            this.pcbDisparo.Image = ((System.Drawing.Image)(resources.GetObject("pcbDisparo.Image")));
            this.pcbDisparo.Location = new System.Drawing.Point(215, 538);
            this.pcbDisparo.Name = "pcbDisparo";
            this.pcbDisparo.Size = new System.Drawing.Size(10, 20);
            this.pcbDisparo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbDisparo.TabIndex = 36;
            this.pcbDisparo.TabStop = false;
            this.pcbDisparo.Visible = false;
            // 
            // lblMensaje
            // 
            this.lblMensaje.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(56)))));
            this.lblMensaje.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMensaje.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMensaje.ForeColor = System.Drawing.Color.White;
            this.lblMensaje.Location = new System.Drawing.Point(40, 350);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(360, 64);
            this.lblMensaje.TabIndex = 37;
            this.lblMensaje.Text = "Pulsa ESPACIO para lanzar la pelota\r\nA / D o Flechas: Mover  |  P: Pausa  |  R: Reiniciar";
            this.lblMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlResumen
            // 
            this.pnlResumen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            this.pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.btnSalir);
            this.pnlResumen.Controls.Add(this.btnJugarDeNuevo);
            this.pnlResumen.Controls.Add(this.lblResumenDatos);
            this.pnlResumen.Controls.Add(this.lblResumenTitulo);
            this.pnlResumen.Location = new System.Drawing.Point(55, 165);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(330, 290);
            this.pnlResumen.TabIndex = 38;
            this.pnlResumen.Visible = false;
            // 
            // lblResumenTitulo
            // 
            this.lblResumenTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblResumenTitulo.ForeColor = System.Drawing.Color.Gold;
            this.lblResumenTitulo.Location = new System.Drawing.Point(15, 16);
            this.lblResumenTitulo.Name = "lblResumenTitulo";
            this.lblResumenTitulo.Size = new System.Drawing.Size(298, 36);
            this.lblResumenTitulo.TabIndex = 0;
            this.lblResumenTitulo.Text = "RESUMEN DE PARTIDA";
            this.lblResumenTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblResumenDatos
            // 
            this.lblResumenDatos.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblResumenDatos.ForeColor = System.Drawing.Color.White;
            this.lblResumenDatos.Location = new System.Drawing.Point(25, 62);
            this.lblResumenDatos.Name = "lblResumenDatos";
            this.lblResumenDatos.Size = new System.Drawing.Size(280, 158);
            this.lblResumenDatos.TabIndex = 1;
            this.lblResumenDatos.Text = "Puntos: 0";
            this.lblResumenDatos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnJugarDeNuevo
            // 
            this.btnJugarDeNuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnJugarDeNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJugarDeNuevo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnJugarDeNuevo.ForeColor = System.Drawing.Color.White;
            this.btnJugarDeNuevo.Location = new System.Drawing.Point(28, 232);
            this.btnJugarDeNuevo.Name = "btnJugarDeNuevo";
            this.btnJugarDeNuevo.Size = new System.Drawing.Size(132, 36);
            this.btnJugarDeNuevo.TabIndex = 2;
            this.btnJugarDeNuevo.Text = "Volver a jugar";
            this.btnJugarDeNuevo.UseVisualStyleBackColor = false;
            this.btnJugarDeNuevo.Click += new System.EventHandler(this.btnJugarDeNuevo_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(174, 232);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(128, 36);
            this.btnSalir.TabIndex = 3;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // Arkanoid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(440, 620);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.pcbDisparo);
            this.Controls.Add(this.pnlHud);
            this.Controls.Add(this.pcbBarra);
            this.Controls.Add(this.pcbPelota);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "Arkanoid";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Arkanoid - 3 Niveles";
            this.Load += new System.EventHandler(this.Arkanoid_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Arkanoid_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Arkanoid_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.pcbPelota)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbBarra)).EndInit();
            this.pnlHud.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pcbVida1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbVida2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbVida3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbIconoBala)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbDisparo)).EndInit();
            this.pnlResumen.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pcbPelota;
        private System.Windows.Forms.Timer timerDireccionBola;
        private System.Windows.Forms.PictureBox pcbBarra;
        private System.Windows.Forms.Panel pnlHud;
        private System.Windows.Forms.Label lblNivel;
        private System.Windows.Forms.PictureBox pcbVida1;
        private System.Windows.Forms.PictureBox pcbVida2;
        private System.Windows.Forms.PictureBox pcbVida3;
        private System.Windows.Forms.Label lblPuntos;
        private System.Windows.Forms.PictureBox pcbIconoBala;
        private System.Windows.Forms.Label lblDisparos;
        private System.Windows.Forms.PictureBox pcbDisparo;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblResumenTitulo;
        private System.Windows.Forms.Label lblResumenDatos;
        private System.Windows.Forms.Button btnJugarDeNuevo;
        private System.Windows.Forms.Button btnSalir;
    }
}
