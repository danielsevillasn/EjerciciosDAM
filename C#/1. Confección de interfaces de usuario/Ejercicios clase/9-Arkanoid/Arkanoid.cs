using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Arkanoid
{
    public partial class Arkanoid : Form
    {
        private readonly Color ColorFondoJuego = Color.FromArgb(20, 24, 38);

        // Módulos del juego
        private readonly GestorRecursos recursos = new GestorRecursos();
        private readonly NivelArkanoid gestorNiveles = new NivelArkanoid();
        private readonly GestorRecords gestorRecords = new GestorRecords();
        private readonly Random aleatorio = new Random();

        // Estado de la pelota y barra
        private int direccion = 1; // 1: Arr-Der, 2: Aba-Der, 3: Aba-Izq, 4: Arr-Izq
        private int desplazamientoPelota = 4;
        private int velocidadBase = 3;
        private int desplazamientoBarra = 8;
        private bool moverIzquierda = false;
        private bool moverDerecha = false;

        // Estado de la partida
        private int nivelActual = 1;
        private int vidas = 3;
        private int puntos = 0;
        private int disparos = 3;
        private bool enJuego = false;
        private bool enPausa = false;
        private bool partidaTerminada = true;

        // Estadísticas y combos
        private int bloquesDestruidos = 0;
        private int powerUpsRecogidos = 0;
        private int vidasPerdidas = 0;
        private int disparosRealizados = 0;
        private int comboActual = 0;
        private int comboMaximo = 0;
        private DateTime inicioPartida;

        // Efectos temporales
        private int ticksEfectoBarra = 0;
        private string textoEfectoBarra = "";
        private int ticksBolaFuego = 0;
        private const int AnchoBarraNormal = 116;

        // Controles dinámicos
        private readonly List<PictureBox> bloques = new List<PictureBox>();
        private readonly List<PictureBox> premios = new List<PictureBox>();

        public Arkanoid()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void Arkanoid_Load(object sender, EventArgs e)
        {
            recursos.CargarTodas(ColorFondoJuego);
            AsignarImagenesIniciales();
            gestorRecords.Cargar();
            MostrarMenuPrincipal();
        }

        private void AsignarImagenesIniciales()
        {
            if (recursos.Corazon != null)
            {
                pcbVida1.Image = recursos.Corazon;
                pcbVida2.Image = recursos.Corazon;
                pcbVida3.Image = recursos.Corazon;
                pcbLeyVida.Image = recursos.Corazon;
            }
            if (recursos.Bala != null)
            {
                pcbIconoBala.Image = recursos.Bala;
                pcbDisparo.Image = recursos.Bala;
            }
            if (recursos.BalaExtra != null) pcbLeyBala.Image = recursos.BalaExtra;
            if (recursos.BarraMax != null) pcbLeyMax.Image = recursos.BarraMax;
            if (recursos.BarraMin != null) pcbLeyMini.Image = recursos.BarraMin;
            if (recursos.BolaFuego != null) pcbLeyFuego.Image = recursos.BolaFuego;
            if (recursos.Calavera != null) pcbLeyCalavera.Image = recursos.Calavera;
            if (recursos.BarraNormal != null) pcbBarra.Image = recursos.BarraNormal;
            if (recursos.PelotaNormal != null) pcbPelota.Image = recursos.PelotaNormal;
            if (recursos.Logo != null)
            {
                pcbLogoInicio.Image = recursos.Logo;
                Bitmap bmpLogo = new Bitmap(recursos.Logo);
                this.Icon = Icon.FromHandle(bmpLogo.GetHicon());
            }
        }

        private void MostrarMenuPrincipal()
        {
            enJuego = false;
            enPausa = false;
            partidaTerminada = true;
            timerDireccionBola.Stop();
            pnlResumen.Visible = false;
            pnlInicio.Visible = true;
            pnlInicio.BringToFront();
            ActualizarTextoRecords();
        }

        private void IniciarPartida()
        {
            if (rbtnFacil.Checked)
            {
                velocidadBase = 2;
                vidas = 3;
                disparos = 5;
            }
            else if (rbtnDificil.Checked)
            {
                velocidadBase = 4;
                vidas = 2;
                disparos = 2;
            }
            else
            {
                velocidadBase = 3;
                vidas = 3;
                disparos = 3;
            }

            nivelActual = 1;
            puntos = 0;
            bloquesDestruidos = 0;
            powerUpsRecogidos = 0;
            vidasPerdidas = 0;
            disparosRealizados = 0;
            comboActual = 0;
            comboMaximo = 0;
            inicioPartida = DateTime.Now;

            enPausa = false;
            partidaTerminada = false;
            moverIzquierda = false;
            moverDerecha = false;
            btnPausa.Text = "Pausa";

            pnlResumen.Visible = false;
            lblCombo.Visible = false;
            lblEfecto.Visible = false;

            ActualizarHud();
            CargarNivel(nivelActual);
            timerDireccionBola.Start();
            this.Focus();
        }

        private void CargarNivel(int nivel)
        {
            LimpiarBloquesYPremios();
            RestaurarEfectos();

            enJuego = false;
            pcbDisparo.Visible = false;
            comboActual = 0;
            lblCombo.Visible = false;
            desplazamientoPelota = velocidadBase + nivel;

            int[,] mapa = gestorNiveles.ObtenerMapa(nivel);
            int filas = mapa.GetLength(0);
            int columnas = mapa.GetLength(1);
            int anchoBloque = 46;
            int altoBloque = 32;
            int separacion = 10;
            int margenIzq = (ClientSize.Width - (columnas * anchoBloque + (columnas - 1) * separacion)) / 2;
            int margenSup = pnlHud.Bottom + 20;

            for (int f = 0; f < filas; f++)
            {
                for (int c = 0; c < columnas; c++)
                {
                    int tipo = mapa[f, c];
                    if (tipo == 0) continue;

                    int x = margenIzq + c * (anchoBloque + separacion);
                    int y = margenSup + f * (altoBloque + separacion);
                    PictureBox bloque = gestorNiveles.CrearBloque(tipo, x, y, anchoBloque, altoBloque, recursos, ColorFondoJuego);

                    this.Controls.Add(bloque);
                    bloques.Add(bloque);
                }
            }

            pcbBarra.Left = (ClientSize.Width - pcbBarra.Width) / 2;
            ColocarPelotaEnBarra();

            lblMensaje.Text = "NIVEL " + nivel + "\nPulsa ESPACIO para lanzar";
            lblMensaje.Visible = true;
            lblMensaje.BringToFront();
            ActualizarHud();
        }

        private void LimpiarBloquesYPremios()
        {
            foreach (PictureBox b in bloques)
            {
                this.Controls.Remove(b);
                b.Dispose();
            }
            bloques.Clear();

            foreach (PictureBox p in premios)
            {
                this.Controls.Remove(p);
                p.Dispose();
            }
            premios.Clear();
        }

        private void RestaurarEfectos()
        {
            ticksEfectoBarra = 0;
            textoEfectoBarra = "";
            ticksBolaFuego = 0;
            pcbBarra.Width = AnchoBarraNormal;
            if (recursos.BarraNormal != null) pcbBarra.Image = recursos.BarraNormal;
            if (recursos.PelotaNormal != null) pcbPelota.Image = recursos.PelotaNormal;
            lblEfecto.Visible = false;
        }

        private void ActualizarHud()
        {
            lblNivel.Text = "Nivel " + nivelActual + "/" + NivelArkanoid.TotalNiveles;
            lblPuntos.Text = "Puntos: " + puntos;
            lblDisparos.Text = "x" + disparos;
            pcbVida1.Visible = (vidas >= 1);
            pcbVida2.Visible = (vidas >= 2);
            pcbVida3.Visible = (vidas >= 3);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (enPausa || partidaTerminada) return;

            if (moverIzquierda && pcbBarra.Left > 0)
            {
                pcbBarra.Left = Math.Max(0, pcbBarra.Left - desplazamientoBarra);
            }
            if (moverDerecha && pcbBarra.Right < ClientSize.Width)
            {
                pcbBarra.Left = Math.Min(ClientSize.Width - pcbBarra.Width, pcbBarra.Left + desplazamientoBarra);
            }

            if (!enJuego)
            {
                ColocarPelotaEnBarra();
                return;
            }

            ActualizarEfectosTemporales();
            MoverPelota();

            // Rebote con la barra
            if ((direccion == 2 || direccion == 3) && pcbPelota.Bounds.IntersectsWith(pcbBarra.Bounds))
            {
                pcbPelota.Top = pcbBarra.Top - pcbPelota.Height;
                int centroPelota = pcbPelota.Left + (pcbPelota.Width / 2);
                int centroBarra = pcbBarra.Left + (pcbBarra.Width / 2);
                direccion = (centroPelota < centroBarra) ? 4 : 1;

                comboActual = 0;
                lblCombo.Visible = false;
            }

            if (pcbPelota.Bottom >= ClientSize.Height)
            {
                PerderVida();
                return;
            }

            // Colisión de la pelota con los bloques
            for (int i = 0; i < bloques.Count; i++)
            {
                PictureBox bloque = bloques[i];
                if (pcbPelota.Bounds.IntersectsWith(bloque.Bounds))
                {
                    bool sigueVivo = (ticksBolaFuego <= 0 && bloque.Tag.ToString() == "2");
                    if (ticksBolaFuego <= 0)
                    {
                        InvertirDireccionVertical();
                        if (sigueVivo)
                        {
                            // Separar la pelota del bloque de madera para evitar rebotes dobles
                            pcbPelota.Top = (direccion == 2 || direccion == 3)
                                ? bloque.Bottom + 1
                                : bloque.Top - pcbPelota.Height - 1;
                        }
                    }

                    GolpearBloque(i, ticksBolaFuego > 0);
                    break;
                }
            }

            MoverDisparo();
            MoverPremios();
        }

        private void ActualizarEfectosTemporales()
        {
            if (ticksEfectoBarra > 0)
            {
                ticksEfectoBarra--;
                if (ticksEfectoBarra == 0)
                {
                    textoEfectoBarra = "";
                    pcbBarra.Width = AnchoBarraNormal;
                    if (pcbBarra.Right > ClientSize.Width)
                    {
                        pcbBarra.Left = ClientSize.Width - pcbBarra.Width;
                    }
                    if (recursos.BarraNormal != null) pcbBarra.Image = recursos.BarraNormal;
                }
            }

            if (ticksBolaFuego > 0)
            {
                ticksBolaFuego--;
                if (ticksBolaFuego == 0 && recursos.PelotaNormal != null)
                {
                    pcbPelota.Image = recursos.PelotaNormal;
                }
            }

            string texto = "";
            if (ticksBolaFuego > 0)
            {
                texto += "Fuego: " + ((ticksBolaFuego + 59) / 60) + "s";
            }
            if (ticksEfectoBarra > 0)
            {
                if (texto != "") texto += "  |  ";
                texto += textoEfectoBarra + ": " + ((ticksEfectoBarra + 59) / 60) + "s";
            }

            lblEfecto.Text = texto;
            lblEfecto.Visible = (texto != "");
        }

        private void MoverPelota()
        {
            int limiteSuperior = pnlHud.Bottom;

            switch (direccion)
            {
                case 1:
                    if (pcbPelota.Top <= limiteSuperior) direccion = 2;
                    else if (pcbPelota.Right >= ClientSize.Width) direccion = 4;
                    else
                    {
                        pcbPelota.Top -= desplazamientoPelota;
                        pcbPelota.Left += desplazamientoPelota;
                    }
                    break;
                case 2:
                    if (pcbPelota.Right >= ClientSize.Width) direccion = 3;
                    else
                    {
                        pcbPelota.Top += desplazamientoPelota;
                        pcbPelota.Left += desplazamientoPelota;
                    }
                    break;
                case 3:
                    if (pcbPelota.Left <= 0) direccion = 2;
                    else
                    {
                        pcbPelota.Top += desplazamientoPelota;
                        pcbPelota.Left -= desplazamientoPelota;
                    }
                    break;
                case 4:
                    if (pcbPelota.Top <= limiteSuperior) direccion = 3;
                    else if (pcbPelota.Left <= 0) direccion = 1;
                    else
                    {
                        pcbPelota.Top -= desplazamientoPelota;
                        pcbPelota.Left -= desplazamientoPelota;
                    }
                    break;
            }
        }

        private void InvertirDireccionVertical()
        {
            if (direccion == 1) direccion = 2;
            else if (direccion == 2) direccion = 1;
            else if (direccion == 3) direccion = 4;
            else if (direccion == 4) direccion = 3;
        }

        private void MoverDisparo()
        {
            if (!pcbDisparo.Visible) return;

            pcbDisparo.Top -= 12;
            if (pcbDisparo.Top <= pnlHud.Bottom)
            {
                pcbDisparo.Visible = false;
                return;
            }

            for (int i = 0; i < bloques.Count; i++)
            {
                if (pcbDisparo.Bounds.IntersectsWith(bloques[i].Bounds))
                {
                    pcbDisparo.Visible = false;
                    GolpearBloque(i, false);
                    break;
                }
            }
        }

        private void MoverPremios()
        {
            for (int i = premios.Count - 1; i >= 0; i--)
            {
                PictureBox premio = premios[i];
                premio.Top += 4;

                if (premio.Bounds.IntersectsWith(pcbBarra.Bounds))
                {
                    AplicarPremio(premio.Tag.ToString());
                    this.Controls.Remove(premio);
                    premio.Dispose();
                    premios.RemoveAt(i);
                }
                else if (premio.Top >= ClientSize.Height)
                {
                    this.Controls.Remove(premio);
                    premio.Dispose();
                    premios.RemoveAt(i);
                }
            }
        }

        private void GolpearBloque(int indice, bool golpeFuego)
        {
            PictureBox bloque = bloques[indice];

            if (!golpeFuego && bloque.Tag.ToString() == "2")
            {
                bloque.Tag = "1";
                if (recursos.MaderaRota != null) bloque.Image = recursos.MaderaRota;
                puntos += 5;
            }
            else
            {
                int xPremio = bloque.Left + bloque.Width / 2 - 12;
                int yPremio = bloque.Top;

                // Eliminar inmediatamente de pantalla y lista para que nunca vuelva a colisionar
                this.Controls.Remove(bloque);
                bloques.RemoveAt(indice);
                bloque.Dispose();

                bloquesDestruidos++;
                comboActual++;
                if (comboActual > comboMaximo) comboMaximo = comboActual;

                int multiplicador = (comboActual >= 6) ? 3 : (comboActual >= 3 ? 2 : 1);
                puntos += 10 * multiplicador;

                if (multiplicador > 1)
                {
                    lblCombo.Text = "Combo x" + multiplicador + " (" + comboActual + ")";
                    lblCombo.Visible = true;
                }

                if (aleatorio.Next(100) < 25)
                {
                    GenerarPremio(xPremio, yPremio);
                }
            }

            ActualizarHud();

            if (bloques.Count == 0)
            {
                AvanzarNivel();
            }
        }

        private void GenerarPremio(int x, int y)
        {
            int tipo = aleatorio.Next(6);
            PictureBox premio = new PictureBox();
            premio.Size = new Size(24, 24);
            premio.Location = new Point(x, y);
            premio.SizeMode = PictureBoxSizeMode.StretchImage;
            premio.BackColor = ColorFondoJuego;

            switch (tipo)
            {
                case 0:
                    premio.Tag = "vida";
                    premio.Image = recursos.Corazon;
                    break;
                case 1:
                    premio.Tag = "bala";
                    premio.Image = recursos.BalaExtra;
                    break;
                case 2:
                    premio.Tag = "grande";
                    premio.Image = recursos.BarraMax;
                    premio.Size = new Size(34, 16);
                    break;
                case 3:
                    premio.Tag = "pequena";
                    premio.Image = recursos.BarraMin;
                    premio.Size = new Size(28, 16);
                    break;
                case 4:
                    premio.Tag = "fuego";
                    premio.Image = recursos.BolaFuego;
                    break;
                default:
                    premio.Tag = "calavera";
                    premio.Image = recursos.Calavera;
                    break;
            }

            this.Controls.Add(premio);
            premio.BringToFront();
            premios.Add(premio);
        }

        private void AplicarPremio(string tipo)
        {
            if (tipo == "calavera")
            {
                PerderVida();
                return;
            }

            powerUpsRecogidos++;

            switch (tipo)
            {
                case "vida":
                    if (vidas < 3) vidas++;
                    puntos += 15;
                    break;
                case "bala":
                    disparos += 2;
                    puntos += 10;
                    break;
                case "grande":
                    pcbBarra.Width = 156;
                    if (pcbBarra.Right > ClientSize.Width)
                        pcbBarra.Left = ClientSize.Width - pcbBarra.Width;
                    if (recursos.BarraMax != null) pcbBarra.Image = recursos.BarraMax;
                    textoEfectoBarra = "Barra XL";
                    ticksEfectoBarra = 500;
                    break;
                case "pequena":
                    pcbBarra.Width = 80;
                    if (recursos.BarraMin != null) pcbBarra.Image = recursos.BarraMin;
                    textoEfectoBarra = "Barra Mini";
                    ticksEfectoBarra = 450;
                    break;
                case "fuego":
                    if (recursos.BolaFuego != null) pcbPelota.Image = recursos.BolaFuego;
                    ticksBolaFuego = 400;
                    break;
            }

            ActualizarHud();
        }

        private void AvanzarNivel()
        {
            enJuego = false;
            moverIzquierda = false;
            moverDerecha = false;

            if (nivelActual < NivelArkanoid.TotalNiveles)
            {
                MessageBox.Show("¡Nivel " + nivelActual + " completado!\nPuntos acumulados: " + puntos, "Arkanoid");
                nivelActual++;
                disparos += 2;
                CargarNivel(nivelActual);
            }
            else
            {
                MostrarResumen(true);
            }
        }

        private void PerderVida()
        {
            vidas--;
            vidasPerdidas++;
            comboActual = 0;
            lblCombo.Visible = false;
            RestaurarEfectos();
            ActualizarHud();

            if (vidas <= 0)
            {
                MostrarResumen(false);
            }
            else
            {
                enJuego = false;
                pcbDisparo.Visible = false;
                ColocarPelotaEnBarra();
                lblMensaje.Text = "¡Cuidado! Te quedan " + vidas + " vida(s)\nPulsa ESPACIO para continuar";
                lblMensaje.Visible = true;
                lblMensaje.BringToFront();
            }
        }

        private void MostrarResumen(bool victoria)
        {
            enJuego = false;
            partidaTerminada = true;
            moverIzquierda = false;
            moverDerecha = false;
            pcbDisparo.Visible = false;
            lblMensaje.Visible = false;
            lblEfecto.Visible = false;
            lblCombo.Visible = false;
            timerDireccionBola.Stop();

            TimeSpan duracion = DateTime.Now - inicioPartida;

            lblResumenTitulo.Text = victoria ? "¡VICTORIA!" : "GAME OVER";
            lblResumenTitulo.ForeColor = victoria ? Color.Gold : Color.Tomato;
            lblResumenDatos.Text =
                "Puntuación final: " + puntos + "\n" +
                "Nivel alcanzado: " + nivelActual + " / " + NivelArkanoid.TotalNiveles + "\n" +
                "Tiempo de partida: " + duracion.ToString(@"mm\:ss") + "\n" +
                "Bloques destruidos: " + bloquesDestruidos + "   |   Combo máx: " + comboMaximo + "\n" +
                "Power-ups recogidos: " + powerUpsRecogidos + "\n" +
                "Vidas perdidas: " + vidasPerdidas + "   |   Disparos: " + disparosRealizados;

            txtNombre.Text = "";
            txtNombre.Enabled = true;
            btnGuardarRecord.Enabled = true;
            ActualizarTextoRecords();

            pnlResumen.Visible = true;
            pnlResumen.BringToFront();
            txtNombre.Focus();
        }

        private void ActualizarTextoRecords()
        {
            string texto = gestorRecords.ObtenerTextoTop5();
            lblTopRecordsInicio.Text = texto;
            lblTopRecordsResumen.Text = texto;
        }

        private void AlternarPausa()
        {
            if (partidaTerminada) return;

            enPausa = !enPausa;
            moverIzquierda = false;
            moverDerecha = false;
            btnPausa.Text = enPausa ? "Seguir" : "Pausa";
            lblMensaje.Text = "JUEGO EN PAUSA\nPulsa ESC, P o el botón para continuar";
            lblMensaje.Visible = enPausa;
            if (enPausa) lblMensaje.BringToFront();
            this.Focus();
        }

        private void ColocarPelotaEnBarra()
        {
            pcbPelota.Left = pcbBarra.Left + (pcbBarra.Width - pcbPelota.Width) / 2;
            pcbPelota.Top = pcbBarra.Top - pcbPelota.Height;
        }

        private void btnJugar_Click(object sender, EventArgs e)
        {
            pnlInicio.Visible = false;
            IniciarPartida();
        }

        private void btnPausa_Click(object sender, EventArgs e)
        {
            AlternarPausa();
        }

        private void btnGuardarRecord_Click(object sender, EventArgs e)
        {
            gestorRecords.AgregarYGuardar(txtNombre.Text, puntos, nivelActual);
            ActualizarTextoRecords();
            txtNombre.Enabled = false;
            btnGuardarRecord.Enabled = false;
        }

        private void btnJugarDeNuevo_Click(object sender, EventArgs e)
        {
            IniciarPartida();
        }

        private void btnMenuPrincipal_Click(object sender, EventArgs e)
        {
            MostrarMenuPrincipal();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Arkanoid_KeyDown(object sender, KeyEventArgs e)
        {
            if (partidaTerminada) return;

            if (e.KeyCode == Keys.P || e.KeyCode == Keys.Escape)
            {
                AlternarPausa();
                return;
            }

            if (e.KeyCode == Keys.R)
            {
                IniciarPartida();
                return;
            }

            if (enPausa) return;

            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left)
            {
                moverIzquierda = true;
            }

            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right)
            {
                moverDerecha = true;
            }

            if (e.KeyCode == Keys.Space)
            {
                if (!enJuego)
                {
                    enJuego = true;
                    lblMensaje.Visible = false;
                    direccion = 1;
                }
                else if (disparos > 0 && !pcbDisparo.Visible)
                {
                    disparos--;
                    disparosRealizados++;
                    ActualizarHud();
                    pcbDisparo.Left = pcbBarra.Left + (pcbBarra.Width - pcbDisparo.Width) / 2;
                    pcbDisparo.Top = pcbBarra.Top - pcbDisparo.Height;
                    pcbDisparo.Visible = true;
                }
            }
        }

        private void Arkanoid_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left)
            {
                moverIzquierda = false;
            }

            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right)
            {
                moverDerecha = false;
            }
        }
    }
}
