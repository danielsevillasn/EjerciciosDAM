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
            this.btnPausa = new System.Windows.Forms.Button();
            this.pcbDisparo = new System.Windows.Forms.PictureBox();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.lblEfecto = new System.Windows.Forms.Label();
            this.lblCombo = new System.Windows.Forms.Label();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.btnMenuPrincipal = new System.Windows.Forms.Button();
            this.lblTopRecordsResumen = new System.Windows.Forms.Label();
            this.btnGuardarRecord = new System.Windows.Forms.Button();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNombreRecord = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnJugarDeNuevo = new System.Windows.Forms.Button();
            this.lblResumenDatos = new System.Windows.Forms.Label();
            this.lblResumenTitulo = new System.Windows.Forms.Label();
            this.pnlInicio = new System.Windows.Forms.Panel();
            this.lblTopRecordsInicio = new System.Windows.Forms.Label();
            this.btnJugar = new System.Windows.Forms.Button();
            this.grpLeyenda = new System.Windows.Forms.GroupBox();
            this.lblLeyCalavera = new System.Windows.Forms.Label();
            this.pcbLeyCalavera = new System.Windows.Forms.PictureBox();
            this.lblLeyFuego = new System.Windows.Forms.Label();
            this.pcbLeyFuego = new System.Windows.Forms.PictureBox();
            this.lblLeyMini = new System.Windows.Forms.Label();
            this.pcbLeyMini = new System.Windows.Forms.PictureBox();
            this.lblLeyMax = new System.Windows.Forms.Label();
            this.pcbLeyMax = new System.Windows.Forms.PictureBox();
            this.lblLeyBala = new System.Windows.Forms.Label();
            this.pcbLeyBala = new System.Windows.Forms.PictureBox();
            this.lblLeyVida = new System.Windows.Forms.Label();
            this.pcbLeyVida = new System.Windows.Forms.PictureBox();
            this.grpDificultad = new System.Windows.Forms.GroupBox();
            this.rbtnDificil = new System.Windows.Forms.RadioButton();
            this.rbtnNormal = new System.Windows.Forms.RadioButton();
            this.rbtnFacil = new System.Windows.Forms.RadioButton();
            this.lblSubtituloInicio = new System.Windows.Forms.Label();
            this.lblTituloInicio = new System.Windows.Forms.Label();
            this.pcbLogoInicio = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pcbPelota)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbBarra)).BeginInit();
            this.pnlHud.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbVida1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbVida2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbVida3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbIconoBala)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbDisparo)).BeginInit();
            this.pnlResumen.SuspendLayout();
            this.pnlInicio.SuspendLayout();
            this.grpLeyenda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLeyCalavera)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLeyFuego)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLeyMini)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLeyMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLeyBala)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLeyVida)).BeginInit();
            this.grpDificultad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLogoInicio)).BeginInit();
            this.SuspendLayout();
            // 
            // pcbPelota
            // 
            this.pcbPelota.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.pcbPelota.Image = ((System.Drawing.Image)(resources.GetObject("pcbPelota.Image")));
            this.pcbPelota.Location = new System.Drawing.Point(209, 538);
            this.pcbPelota.Name = "pcbPelota";
            this.pcbPelota.Size = new System.Drawing.Size(22, 22);
            this.pcbPelota.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Normal;
            this.pcbPelota.TabIndex = 0;
            this.pcbPelota.TabStop = false;
            // 
            // timerDireccionBola
            // 
            this.timerDireccionBola.Enabled = true;
            this.timerDireccionBola.Interval = 20;
            this.timerDireccionBola.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pcbBarra
            // 
            this.pcbBarra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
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
            this.pnlHud.Controls.Add(this.btnPausa);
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
            this.lblNivel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNivel.ForeColor = System.Drawing.Color.Gold;
            this.lblNivel.Location = new System.Drawing.Point(96, 14);
            this.lblNivel.Name = "lblNivel";
            this.lblNivel.Size = new System.Drawing.Size(80, 24);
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
            this.lblPuntos.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPuntos.ForeColor = System.Drawing.Color.White;
            this.lblPuntos.Location = new System.Drawing.Point(178, 14);
            this.lblPuntos.Name = "lblPuntos";
            this.lblPuntos.Size = new System.Drawing.Size(114, 24);
            this.lblPuntos.TabIndex = 33;
            this.lblPuntos.Text = "Puntos: 0";
            this.lblPuntos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pcbIconoBala
            // 
            this.pcbIconoBala.BackColor = System.Drawing.Color.Transparent;
            this.pcbIconoBala.Image = ((System.Drawing.Image)(resources.GetObject("pcbIconoBala.Image")));
            this.pcbIconoBala.Location = new System.Drawing.Point(296, 13);
            this.pcbIconoBala.Name = "pcbIconoBala";
            this.pcbIconoBala.Size = new System.Drawing.Size(14, 24);
            this.pcbIconoBala.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbIconoBala.TabIndex = 34;
            this.pcbIconoBala.TabStop = false;
            // 
            // lblDisparos
            // 
            this.lblDisparos.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDisparos.ForeColor = System.Drawing.Color.Cyan;
            this.lblDisparos.Location = new System.Drawing.Point(314, 14);
            this.lblDisparos.Name = "lblDisparos";
            this.lblDisparos.Size = new System.Drawing.Size(38, 24);
            this.lblDisparos.TabIndex = 35;
            this.lblDisparos.Text = "x3";
            this.lblDisparos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnPausa
            // 
            this.btnPausa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(62)))), ((int)(((byte)(94)))));
            this.btnPausa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPausa.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPausa.ForeColor = System.Drawing.Color.White;
            this.btnPausa.Location = new System.Drawing.Point(358, 11);
            this.btnPausa.Name = "btnPausa";
            this.btnPausa.Size = new System.Drawing.Size(70, 30);
            this.btnPausa.TabIndex = 37;
            this.btnPausa.TabStop = false;
            this.btnPausa.Text = "Pausa";
            this.btnPausa.UseVisualStyleBackColor = false;
            this.btnPausa.Click += new System.EventHandler(this.btnPausa_Click);
            // 
            // pcbDisparo
            // 
            this.pcbDisparo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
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
            // lblEfecto
            // 
            this.lblEfecto.BackColor = System.Drawing.Color.Transparent;
            this.lblEfecto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEfecto.ForeColor = System.Drawing.Color.Orange;
            this.lblEfecto.Location = new System.Drawing.Point(12, 592);
            this.lblEfecto.Name = "lblEfecto";
            this.lblEfecto.Size = new System.Drawing.Size(240, 20);
            this.lblEfecto.TabIndex = 39;
            this.lblEfecto.Text = "";
            this.lblEfecto.Visible = false;
            // 
            // lblCombo
            // 
            this.lblCombo.BackColor = System.Drawing.Color.Transparent;
            this.lblCombo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCombo.ForeColor = System.Drawing.Color.LightGreen;
            this.lblCombo.Location = new System.Drawing.Point(260, 592);
            this.lblCombo.Name = "lblCombo";
            this.lblCombo.Size = new System.Drawing.Size(168, 20);
            this.lblCombo.TabIndex = 40;
            this.lblCombo.Text = "";
            this.lblCombo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCombo.Visible = false;
            // 
            // pnlResumen
            // 
            this.pnlResumen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            this.pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.btnMenuPrincipal);
            this.pnlResumen.Controls.Add(this.lblTopRecordsResumen);
            this.pnlResumen.Controls.Add(this.btnGuardarRecord);
            this.pnlResumen.Controls.Add(this.txtNombre);
            this.pnlResumen.Controls.Add(this.lblNombreRecord);
            this.pnlResumen.Controls.Add(this.btnSalir);
            this.pnlResumen.Controls.Add(this.btnJugarDeNuevo);
            this.pnlResumen.Controls.Add(this.lblResumenDatos);
            this.pnlResumen.Controls.Add(this.lblResumenTitulo);
            this.pnlResumen.Location = new System.Drawing.Point(35, 76);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(370, 470);
            this.pnlResumen.TabIndex = 38;
            this.pnlResumen.Visible = false;
            // 
            // lblResumenTitulo
            // 
            this.lblResumenTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblResumenTitulo.ForeColor = System.Drawing.Color.Gold;
            this.lblResumenTitulo.Location = new System.Drawing.Point(15, 10);
            this.lblResumenTitulo.Name = "lblResumenTitulo";
            this.lblResumenTitulo.Size = new System.Drawing.Size(338, 34);
            this.lblResumenTitulo.TabIndex = 0;
            this.lblResumenTitulo.Text = "RESUMEN DE PARTIDA";
            this.lblResumenTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblResumenDatos
            // 
            this.lblResumenDatos.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblResumenDatos.ForeColor = System.Drawing.Color.White;
            this.lblResumenDatos.Location = new System.Drawing.Point(20, 48);
            this.lblResumenDatos.Name = "lblResumenDatos";
            this.lblResumenDatos.Size = new System.Drawing.Size(330, 146);
            this.lblResumenDatos.TabIndex = 1;
            this.lblResumenDatos.Text = "Puntos: 0";
            // 
            // lblNombreRecord
            // 
            this.lblNombreRecord.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombreRecord.ForeColor = System.Drawing.Color.Cyan;
            this.lblNombreRecord.Location = new System.Drawing.Point(20, 198);
            this.lblNombreRecord.Name = "lblNombreRecord";
            this.lblNombreRecord.Size = new System.Drawing.Size(330, 20);
            this.lblNombreRecord.TabIndex = 4;
            this.lblNombreRecord.Text = "Guarda tu puntuación (nombre):";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(20, 222);
            this.txtNombre.MaxLength = 14;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(205, 25);
            this.txtNombre.TabIndex = 5;
            // 
            // btnGuardarRecord
            // 
            this.btnGuardarRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(164)))));
            this.btnGuardarRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarRecord.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardarRecord.ForeColor = System.Drawing.Color.White;
            this.btnGuardarRecord.Location = new System.Drawing.Point(232, 221);
            this.btnGuardarRecord.Name = "btnGuardarRecord";
            this.btnGuardarRecord.Size = new System.Drawing.Size(116, 27);
            this.btnGuardarRecord.TabIndex = 6;
            this.btnGuardarRecord.Text = "Guardar récord";
            this.btnGuardarRecord.UseVisualStyleBackColor = false;
            this.btnGuardarRecord.Click += new System.EventHandler(this.btnGuardarRecord_Click);
            // 
            // lblTopRecordsResumen
            // 
            this.lblTopRecordsResumen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.lblTopRecordsResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTopRecordsResumen.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular);
            this.lblTopRecordsResumen.ForeColor = System.Drawing.Color.Gold;
            this.lblTopRecordsResumen.Location = new System.Drawing.Point(20, 258);
            this.lblTopRecordsResumen.Name = "lblTopRecordsResumen";
            this.lblTopRecordsResumen.Padding = new System.Windows.Forms.Padding(6);
            this.lblTopRecordsResumen.Size = new System.Drawing.Size(328, 144);
            this.lblTopRecordsResumen.TabIndex = 7;
            this.lblTopRecordsResumen.Text = "TOP 5 RÉCORDS";
            // 
            // btnJugarDeNuevo
            // 
            this.btnJugarDeNuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnJugarDeNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJugarDeNuevo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnJugarDeNuevo.ForeColor = System.Drawing.Color.White;
            this.btnJugarDeNuevo.Location = new System.Drawing.Point(20, 414);
            this.btnJugarDeNuevo.Name = "btnJugarDeNuevo";
            this.btnJugarDeNuevo.Size = new System.Drawing.Size(115, 36);
            this.btnJugarDeNuevo.TabIndex = 2;
            this.btnJugarDeNuevo.Text = "Reintentar";
            this.btnJugarDeNuevo.UseVisualStyleBackColor = false;
            this.btnJugarDeNuevo.Click += new System.EventHandler(this.btnJugarDeNuevo_Click);
            // 
            // btnMenuPrincipal
            // 
            this.btnMenuPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(110)))));
            this.btnMenuPrincipal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuPrincipal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMenuPrincipal.ForeColor = System.Drawing.Color.White;
            this.btnMenuPrincipal.Location = new System.Drawing.Point(145, 414);
            this.btnMenuPrincipal.Name = "btnMenuPrincipal";
            this.btnMenuPrincipal.Size = new System.Drawing.Size(105, 36);
            this.btnMenuPrincipal.TabIndex = 8;
            this.btnMenuPrincipal.Text = "Menú";
            this.btnMenuPrincipal.UseVisualStyleBackColor = false;
            this.btnMenuPrincipal.Click += new System.EventHandler(this.btnMenuPrincipal_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(260, 414);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(88, 36);
            this.btnSalir.TabIndex = 3;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // pnlInicio
            // 
            this.pnlInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.pnlInicio.Controls.Add(this.pcbLogoInicio);
            this.pnlInicio.Controls.Add(this.lblTopRecordsInicio);
            this.pnlInicio.Controls.Add(this.btnJugar);
            this.pnlInicio.Controls.Add(this.grpLeyenda);
            this.pnlInicio.Controls.Add(this.grpDificultad);
            this.pnlInicio.Controls.Add(this.lblSubtituloInicio);
            this.pnlInicio.Controls.Add(this.lblTituloInicio);
            this.pnlInicio.Location = new System.Drawing.Point(0, 0);
            this.pnlInicio.Name = "pnlInicio";
            this.pnlInicio.Size = new System.Drawing.Size(440, 620);
            this.pnlInicio.TabIndex = 41;
            // 
            // pcbLogoInicio
            // 
            this.pcbLogoInicio.BackColor = System.Drawing.Color.Transparent;
            this.pcbLogoInicio.Location = new System.Drawing.Point(62, 18);
            this.pcbLogoInicio.Name = "pcbLogoInicio";
            this.pcbLogoInicio.Size = new System.Drawing.Size(52, 52);
            this.pcbLogoInicio.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbLogoInicio.TabIndex = 6;
            this.pcbLogoInicio.TabStop = false;
            // 
            // lblTituloInicio
            // 
            this.lblTituloInicio.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTituloInicio.ForeColor = System.Drawing.Color.Gold;
            this.lblTituloInicio.Location = new System.Drawing.Point(120, 18);
            this.lblTituloInicio.Name = "lblTituloInicio";
            this.lblTituloInicio.Size = new System.Drawing.Size(260, 48);
            this.lblTituloInicio.TabIndex = 0;
            this.lblTituloInicio.Text = "ARKANOID";
            this.lblTituloInicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtituloInicio
            // 
            this.lblSubtituloInicio.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSubtituloInicio.ForeColor = System.Drawing.Color.LightGray;
            this.lblSubtituloInicio.Location = new System.Drawing.Point(20, 66);
            this.lblSubtituloInicio.Name = "lblSubtituloInicio";
            this.lblSubtituloInicio.Size = new System.Drawing.Size(400, 22);
            this.lblSubtituloInicio.TabIndex = 1;
            this.lblSubtituloInicio.Text = "3 NIVELES · COMBOS · POWER-UPS";
            this.lblSubtituloInicio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpDificultad
            // 
            this.grpDificultad.Controls.Add(this.rbtnDificil);
            this.grpDificultad.Controls.Add(this.rbtnNormal);
            this.grpDificultad.Controls.Add(this.rbtnFacil);
            this.grpDificultad.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDificultad.ForeColor = System.Drawing.Color.Cyan;
            this.grpDificultad.Location = new System.Drawing.Point(35, 102);
            this.grpDificultad.Name = "grpDificultad";
            this.grpDificultad.Size = new System.Drawing.Size(370, 106);
            this.grpDificultad.TabIndex = 2;
            this.grpDificultad.TabStop = false;
            this.grpDificultad.Text = "Selecciona dificultad";
            // 
            // rbtnFacil
            // 
            this.rbtnFacil.AutoSize = true;
            this.rbtnFacil.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbtnFacil.ForeColor = System.Drawing.Color.White;
            this.rbtnFacil.Location = new System.Drawing.Point(18, 24);
            this.rbtnFacil.Name = "rbtnFacil";
            this.rbtnFacil.Size = new System.Drawing.Size(262, 21);
            this.rbtnFacil.TabIndex = 0;
            this.rbtnFacil.Text = "Fácil (pelota lenta, 3 vidas, 5 disparos)";
            this.rbtnFacil.UseVisualStyleBackColor = true;
            // 
            // rbtnNormal
            // 
            this.rbtnNormal.AutoSize = true;
            this.rbtnNormal.Checked = true;
            this.rbtnNormal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbtnNormal.ForeColor = System.Drawing.Color.White;
            this.rbtnNormal.Location = new System.Drawing.Point(18, 49);
            this.rbtnNormal.Name = "rbtnNormal";
            this.rbtnNormal.Size = new System.Drawing.Size(261, 21);
            this.rbtnNormal.TabIndex = 1;
            this.rbtnNormal.TabStop = true;
            this.rbtnNormal.Text = "Normal (equilibrado, 3 vidas, 3 disparos)";
            this.rbtnNormal.UseVisualStyleBackColor = true;
            // 
            // rbtnDificil
            // 
            this.rbtnDificil.AutoSize = true;
            this.rbtnDificil.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbtnDificil.ForeColor = System.Drawing.Color.White;
            this.rbtnDificil.Location = new System.Drawing.Point(18, 74);
            this.rbtnDificil.Name = "rbtnDificil";
            this.rbtnDificil.Size = new System.Drawing.Size(265, 21);
            this.rbtnDificil.TabIndex = 2;
            this.rbtnDificil.Text = "Difícil (pelota rápida, 2 vidas, 2 disparos)";
            this.rbtnDificil.UseVisualStyleBackColor = true;
            // 
            // grpLeyenda
            // 
            this.grpLeyenda.Controls.Add(this.lblLeyCalavera);
            this.grpLeyenda.Controls.Add(this.pcbLeyCalavera);
            this.grpLeyenda.Controls.Add(this.lblLeyFuego);
            this.grpLeyenda.Controls.Add(this.pcbLeyFuego);
            this.grpLeyenda.Controls.Add(this.lblLeyMini);
            this.grpLeyenda.Controls.Add(this.pcbLeyMini);
            this.grpLeyenda.Controls.Add(this.lblLeyMax);
            this.grpLeyenda.Controls.Add(this.pcbLeyMax);
            this.grpLeyenda.Controls.Add(this.lblLeyBala);
            this.grpLeyenda.Controls.Add(this.pcbLeyBala);
            this.grpLeyenda.Controls.Add(this.lblLeyVida);
            this.grpLeyenda.Controls.Add(this.pcbLeyVida);
            this.grpLeyenda.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpLeyenda.ForeColor = System.Drawing.Color.Cyan;
            this.grpLeyenda.Location = new System.Drawing.Point(35, 220);
            this.grpLeyenda.Name = "grpLeyenda";
            this.grpLeyenda.Size = new System.Drawing.Size(370, 128);
            this.grpLeyenda.TabIndex = 3;
            this.grpLeyenda.TabStop = false;
            this.grpLeyenda.Text = "Power-ups y peligros";
            // 
            // pcbLeyVida
            // 
            this.pcbLeyVida.BackColor = System.Drawing.Color.Transparent;
            this.pcbLeyVida.Location = new System.Drawing.Point(16, 26);
            this.pcbLeyVida.Name = "pcbLeyVida";
            this.pcbLeyVida.Size = new System.Drawing.Size(22, 22);
            this.pcbLeyVida.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbLeyVida.TabIndex = 0;
            this.pcbLeyVida.TabStop = false;
            // 
            // lblLeyVida
            // 
            this.lblLeyVida.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLeyVida.ForeColor = System.Drawing.Color.White;
            this.lblLeyVida.Location = new System.Drawing.Point(44, 28);
            this.lblLeyVida.Name = "lblLeyVida";
            this.lblLeyVida.Size = new System.Drawing.Size(130, 20);
            this.lblLeyVida.TabIndex = 1;
            this.lblLeyVida.Text = "+1 Vida extra";
            // 
            // pcbLeyBala
            // 
            this.pcbLeyBala.BackColor = System.Drawing.Color.Transparent;
            this.pcbLeyBala.Location = new System.Drawing.Point(190, 26);
            this.pcbLeyBala.Name = "pcbLeyBala";
            this.pcbLeyBala.Size = new System.Drawing.Size(22, 22);
            this.pcbLeyBala.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbLeyBala.TabIndex = 2;
            this.pcbLeyBala.TabStop = false;
            // 
            // lblLeyBala
            // 
            this.lblLeyBala.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLeyBala.ForeColor = System.Drawing.Color.White;
            this.lblLeyBala.Location = new System.Drawing.Point(218, 28);
            this.lblLeyBala.Name = "lblLeyBala";
            this.lblLeyBala.Size = new System.Drawing.Size(140, 20);
            this.lblLeyBala.TabIndex = 3;
            this.lblLeyBala.Text = "+2 Disparos extra";
            // 
            // pcbLeyMax
            // 
            this.pcbLeyMax.BackColor = System.Drawing.Color.Transparent;
            this.pcbLeyMax.Location = new System.Drawing.Point(14, 62);
            this.pcbLeyMax.Name = "pcbLeyMax";
            this.pcbLeyMax.Size = new System.Drawing.Size(28, 14);
            this.pcbLeyMax.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbLeyMax.TabIndex = 4;
            this.pcbLeyMax.TabStop = false;
            // 
            // lblLeyMax
            // 
            this.lblLeyMax.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLeyMax.ForeColor = System.Drawing.Color.White;
            this.lblLeyMax.Location = new System.Drawing.Point(44, 59);
            this.lblLeyMax.Name = "lblLeyMax";
            this.lblLeyMax.Size = new System.Drawing.Size(130, 20);
            this.lblLeyMax.TabIndex = 5;
            this.lblLeyMax.Text = "Barra grande";
            // 
            // pcbLeyMini
            // 
            this.pcbLeyMini.BackColor = System.Drawing.Color.Transparent;
            this.pcbLeyMini.Location = new System.Drawing.Point(190, 62);
            this.pcbLeyMini.Name = "pcbLeyMini";
            this.pcbLeyMini.Size = new System.Drawing.Size(22, 14);
            this.pcbLeyMini.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbLeyMini.TabIndex = 6;
            this.pcbLeyMini.TabStop = false;
            // 
            // lblLeyMini
            // 
            this.lblLeyMini.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLeyMini.ForeColor = System.Drawing.Color.White;
            this.lblLeyMini.Location = new System.Drawing.Point(218, 59);
            this.lblLeyMini.Name = "lblLeyMini";
            this.lblLeyMini.Size = new System.Drawing.Size(140, 20);
            this.lblLeyMini.TabIndex = 7;
            this.lblLeyMini.Text = "Barra pequeña";
            // 
            // pcbLeyFuego
            // 
            this.pcbLeyFuego.BackColor = System.Drawing.Color.Transparent;
            this.pcbLeyFuego.Location = new System.Drawing.Point(16, 90);
            this.pcbLeyFuego.Name = "pcbLeyFuego";
            this.pcbLeyFuego.Size = new System.Drawing.Size(22, 22);
            this.pcbLeyFuego.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbLeyFuego.TabIndex = 8;
            this.pcbLeyFuego.TabStop = false;
            // 
            // lblLeyFuego
            // 
            this.lblLeyFuego.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLeyFuego.ForeColor = System.Drawing.Color.White;
            this.lblLeyFuego.Location = new System.Drawing.Point(44, 92);
            this.lblLeyFuego.Name = "lblLeyFuego";
            this.lblLeyFuego.Size = new System.Drawing.Size(130, 20);
            this.lblLeyFuego.TabIndex = 9;
            this.lblLeyFuego.Text = "Bola de fuego";
            // 
            // pcbLeyCalavera
            // 
            this.pcbLeyCalavera.BackColor = System.Drawing.Color.Transparent;
            this.pcbLeyCalavera.Location = new System.Drawing.Point(190, 90);
            this.pcbLeyCalavera.Name = "pcbLeyCalavera";
            this.pcbLeyCalavera.Size = new System.Drawing.Size(22, 22);
            this.pcbLeyCalavera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbLeyCalavera.TabIndex = 10;
            this.pcbLeyCalavera.TabStop = false;
            // 
            // lblLeyCalavera
            // 
            this.lblLeyCalavera.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLeyCalavera.ForeColor = System.Drawing.Color.Tomato;
            this.lblLeyCalavera.Location = new System.Drawing.Point(218, 92);
            this.lblLeyCalavera.Name = "lblLeyCalavera";
            this.lblLeyCalavera.Size = new System.Drawing.Size(140, 20);
            this.lblLeyCalavera.TabIndex = 11;
            this.lblLeyCalavera.Text = "Calavera (-1 Vida)";
            // 
            // lblTopRecordsInicio
            // 
            this.lblTopRecordsInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(50)))));
            this.lblTopRecordsInicio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTopRecordsInicio.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblTopRecordsInicio.ForeColor = System.Drawing.Color.Gold;
            this.lblTopRecordsInicio.Location = new System.Drawing.Point(35, 362);
            this.lblTopRecordsInicio.Name = "lblTopRecordsInicio";
            this.lblTopRecordsInicio.Padding = new System.Windows.Forms.Padding(8);
            this.lblTopRecordsInicio.Size = new System.Drawing.Size(370, 165);
            this.lblTopRecordsInicio.TabIndex = 5;
            this.lblTopRecordsInicio.Text = "TOP 5 RÉCORDS";
            // 
            // btnJugar
            // 
            this.btnJugar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnJugar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJugar.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnJugar.ForeColor = System.Drawing.Color.White;
            this.btnJugar.Location = new System.Drawing.Point(120, 546);
            this.btnJugar.Name = "btnJugar";
            this.btnJugar.Size = new System.Drawing.Size(200, 46);
            this.btnJugar.TabIndex = 4;
            this.btnJugar.Text = "JUGAR";
            this.btnJugar.UseVisualStyleBackColor = false;
            this.btnJugar.Click += new System.EventHandler(this.btnJugar_Click);
            // 
            // Arkanoid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(440, 620);
            this.Controls.Add(this.pnlInicio);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.lblCombo);
            this.Controls.Add(this.lblEfecto);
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
            this.pnlResumen.PerformLayout();
            this.pnlInicio.ResumeLayout(false);
            this.grpLeyenda.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pcbLeyCalavera)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLeyFuego)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLeyMini)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLeyMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLeyBala)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLeyVida)).EndInit();
            this.grpDificultad.ResumeLayout(false);
            this.grpDificultad.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLogoInicio)).EndInit();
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
        private System.Windows.Forms.Button btnPausa;
        private System.Windows.Forms.PictureBox pcbDisparo;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.Label lblEfecto;
        private System.Windows.Forms.Label lblCombo;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblResumenTitulo;
        private System.Windows.Forms.Label lblResumenDatos;
        private System.Windows.Forms.Label lblNombreRecord;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Button btnGuardarRecord;
        private System.Windows.Forms.Label lblTopRecordsResumen;
        private System.Windows.Forms.Button btnJugarDeNuevo;
        private System.Windows.Forms.Button btnMenuPrincipal;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Panel pnlInicio;
        private System.Windows.Forms.Label lblTituloInicio;
        private System.Windows.Forms.Label lblSubtituloInicio;
        private System.Windows.Forms.GroupBox grpDificultad;
        private System.Windows.Forms.RadioButton rbtnFacil;
        private System.Windows.Forms.RadioButton rbtnNormal;
        private System.Windows.Forms.RadioButton rbtnDificil;
        private System.Windows.Forms.GroupBox grpLeyenda;
        private System.Windows.Forms.PictureBox pcbLeyVida;
        private System.Windows.Forms.Label lblLeyVida;
        private System.Windows.Forms.PictureBox pcbLeyBala;
        private System.Windows.Forms.Label lblLeyBala;
        private System.Windows.Forms.PictureBox pcbLeyMax;
        private System.Windows.Forms.Label lblLeyMax;
        private System.Windows.Forms.PictureBox pcbLeyMini;
        private System.Windows.Forms.Label lblLeyMini;
        private System.Windows.Forms.PictureBox pcbLeyFuego;
        private System.Windows.Forms.Label lblLeyFuego;
        private System.Windows.Forms.PictureBox pcbLeyCalavera;
        private System.Windows.Forms.Label lblLeyCalavera;
        private System.Windows.Forms.Label lblTopRecordsInicio;
        private System.Windows.Forms.Button btnJugar;
        private System.Windows.Forms.PictureBox pcbLogoInicio;
    }
}
