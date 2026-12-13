using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Arkanoid
{
    public partial class Arkanoid : Form
    {
        // Estado de la pelota y movimiento
        private int direccion = 1; // 1: Arr-Der, 2: Aba-Der, 3: Aba-Izq, 4: Arr-Izq
        private int desplazamientoPelota = 4;
        private int desplazamientoBarra = 8;
        private bool moverIzquierda = false;
        private bool moverDerecha = false;

        // Estado de la partida
        private int nivelActual = 1;
        private const int TotalNiveles = 3;
        private int vidas = 3;
        private int puntos = 0;
        private int disparos = 3;
        private int bloquesRestantes = 0;
        private bool enJuego = false;
        private bool enPausa = false;
        private bool partidaTerminada = false;

        // Estadísticas para la pantalla de resumen
        private int bloquesDestruidos = 0;
        private int powerUpsRecogidos = 0;
        private int vidasPerdidas = 0;
        private int disparosRealizados = 0;

        // Temporizadores por ticks para efectos temporales
        private int ticksEfectoBarra = 0;
        private int ticksBolaFuego = 0;
        private const int AnchoBarraNormal = 116;

        // Listas dinámicas de bloques y premios que caen
        private List<PictureBox> bloques = new List<PictureBox>();
        private List<PictureBox> premios = new List<PictureBox>();
        private Random aleatorio = new Random();

        // Imágenes cargadas desde la carpeta Resources
        private Image imgLadrillo;
        private Image imgMadera;
        private Image imgMaderaRota;
        private Image imgBarraNormal;
        private Image imgBarraMax;
        private Image imgBarraMin;
        private Image imgPelotaNormal;
        private Image imgBolaFuego;
        private Image imgBala;
        private Image imgBalaExtra;
        private Image imgCorazon;
        private Image imgCalavera;

        public Arkanoid()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void Arkanoid_Load(object sender, EventArgs e)
        {
            CargarImagenes();
            IniciarPartida();
        }

        // Redimensiona la imagen una sola vez al cargarla para evitar distorsión/rotación al moverse
        private Image CargarImagen(string nombreArchivo, int ancho, int alto)
        {
            string ruta = Path.Combine(Application.StartupPath, "Resources", nombreArchivo);
            if (!File.Exists(ruta)) return null;

            using (Image original = Image.FromFile(ruta))
            {
                return new Bitmap(original, ancho, alto);
            }
        }

        private void CargarImagenes()
        {
            imgLadrillo = CargarImagen("ladrillo.jpg", 46, 32);
            imgMadera = CargarImagen("madera.png", 46, 32);
            imgMaderaRota = CargarImagen("maderarota.png", 46, 32);
            imgBarraNormal = CargarImagen("barra.png", AnchoBarraNormal, 22);
            imgBarraMax = CargarImagen("barramax.png", 156, 22);
            imgBarraMin = CargarImagen("barramin.png", 80, 22);
            imgPelotaNormal = CargarImagen("pelota.png", 22, 22);
            imgBolaFuego = CargarImagen("bolafuego.png", 22, 22);
            imgBala = CargarImagen("bala.png", 14, 24);
            imgBalaExtra = CargarImagen("balaextra.png", 24, 24);
            imgCorazon = CargarImagen("corazon.png", 24, 24);
            imgCalavera = CargarImagen("calavera.png", 24, 24);

            if (imgCorazon != null)
            {
                pcbVida1.Image = imgCorazon;
                pcbVida2.Image = imgCorazon;
                pcbVida3.Image = imgCorazon;
            }
            if (imgBala != null)
            {
                pcbIconoBala.Image = imgBala;
                pcbDisparo.Image = imgBala;
            }
            if (imgBarraNormal != null) pcbBarra.Image = imgBarraNormal;
            if (imgPelotaNormal != null) pcbPelota.Image = imgPelotaNormal;
        }

        private void IniciarPartida()
        {
            nivelActual = 1;
            vidas = 3;
            puntos = 0;
            disparos = 3;
            bloquesDestruidos = 0;
            powerUpsRecogidos = 0;
            vidasPerdidas = 0;
            disparosRealizados = 0;
            enPausa = false;
            partidaTerminada = false;
            moverIzquierda = false;
            moverDerecha = false;

            pnlResumen.Visible = false;
            ActualizarHud();
            CargarNivel(nivelActual);
            timerDireccionBola.Start();
            this.Focus();
        }

        private int[,] ObtenerMapaNivel(int nivel)
        {
            switch (nivel)
            {
                case 1:
                    return new int[,]
                    {
                        { 1, 1, 1, 1, 1, 1, 1 },
                        { 1, 1, 1, 1, 1, 1, 1 },
                        { 2, 1, 2, 1, 2, 1, 2 },
                        { 0, 2, 2, 2, 2, 2, 0 }
                    };
                case 2:
                    return new int[,]
                    {
                        { 0, 0, 2, 2, 2, 0, 0 },
                        { 0, 2, 1, 1, 1, 2, 0 },
                        { 2, 1, 1, 2, 1, 1, 2 },
                        { 1, 2, 1, 1, 1, 2, 1 },
                        { 2, 0, 2, 0, 2, 0, 2 }
                    };
                default: // Nivel 3
                    return new int[,]
                    {
                        { 2, 2, 2, 2, 2, 2, 2 },
                        { 2, 1, 1, 2, 1, 1, 2 },
                        { 2, 1, 2, 2, 2, 1, 2 },
                        { 2, 2, 2, 1, 2, 2, 2 },
                        { 0, 2, 0, 2, 0, 2, 0 }
                    };
            }
        }

        private void CargarNivel(int nivel)
        {
            LimpiarBloquesYPremios();
            RestaurarEfectos();

            enJuego = false;
            pcbDisparo.Visible = false;
            desplazamientoPelota = 3 + nivel; // Nivel 1: 4, Nivel 2: 5, Nivel 3: 6

            int[,] mapa = ObtenerMapaNivel(nivel);
            int filas = mapa.GetLength(0);
            int columnas = mapa.GetLength(1);

            int anchoBloque = 46;
            int altoBloque = 32;
            int separacionX = 10;
            int separacionY = 10;
            int margenIzq = (ClientSize.Width - (columnas * anchoBloque + (columnas - 1) * separacionX)) / 2;
            int margenSup = pnlHud.Bottom + 20;

            bloquesRestantes = 0;

            for (int f = 0; f < filas; f++)
            {
                for (int c = 0; c < columnas; c++)
                {
                    int tipo = mapa[f, c];
                    if (tipo == 0) continue;

                    PictureBox bloque = new PictureBox();
                    bloque.Size = new Size(anchoBloque, altoBloque);
                    bloque.Location = new Point(
                        margenIzq + c * (anchoBloque + separacionX),
                        margenSup + f * (altoBloque + separacionY)
                    );
                    bloque.SizeMode = PictureBoxSizeMode.StretchImage;
                    bloque.BackColor = Color.Transparent;

                    if (tipo == 1)
                    {
                        bloque.Image = imgLadrillo;
                        bloque.Tag = "1";
                    }
                    else if (tipo == 2)
                    {
                        bloque.Image = imgMadera;
                        bloque.Tag = "2";
                    }

                    this.Controls.Add(bloque);
                    bloques.Add(bloque);
                    bloquesRestantes++;
                }
            }

            CentrarBarraYPelota();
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
            ticksBolaFuego = 0;
            pcbBarra.Width = AnchoBarraNormal;
            if (imgBarraNormal != null) pcbBarra.Image = imgBarraNormal;
            if (imgPelotaNormal != null) pcbPelota.Image = imgPelotaNormal;
        }

        private void CentrarBarraYPelota()
        {
            pcbBarra.Left = (ClientSize.Width - pcbBarra.Width) / 2;
            ColocarPelotaEnBarra();
        }

        private void ActualizarHud()
        {
            lblNivel.Text = "Nivel " + nivelActual + "/" + TotalNiveles;
            lblPuntos.Text = "Puntos: " + puntos;
            lblDisparos.Text = "x" + disparos;
            pcbVida1.Visible = (vidas >= 1);
            pcbVida2.Visible = (vidas >= 2);
            pcbVida3.Visible = (vidas >= 3);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (enPausa || partidaTerminada) return;

            // Movimiento fluido de la barra en cada tick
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

            // 1. Movimiento de la pelota (1: Arr-Der, 2: Aba-Der, 3: Aba-Izq, 4: Arr-Izq)
            MoverPelota();

            // 2. Rebote con la barra
            if ((direccion == 2 || direccion == 3) && pcbPelota.Bounds.IntersectsWith(pcbBarra.Bounds))
            {
                pcbPelota.Top = pcbBarra.Top - pcbPelota.Height;
                int centroPelota = pcbPelota.Left + (pcbPelota.Width / 2);
                int centroBarra = pcbBarra.Left + (pcbBarra.Width / 2);
                direccion = (centroPelota < centroBarra) ? 4 : 1;
            }

            // 3. Si la pelota cae por debajo, pierde una vida
            if (pcbPelota.Bottom >= ClientSize.Height)
            {
                PerderVida();
                return;
            }

            // 4. Colisión de la pelota con los bloques
            for (int i = 0; i < bloques.Count; i++)
            {
                PictureBox bloque = bloques[i];
                if (bloque.Visible && pcbPelota.Bounds.IntersectsWith(bloque.Bounds))
                {
                    if (ticksBolaFuego <= 0)
                    {
                        InvertirDireccionVertical();
                    }

                    GolpearBloque(bloque, ticksBolaFuego > 0);
                    break;
                }
            }

            // 5. Movimiento del disparo hacia arriba
            MoverDisparo();

            // 6. Movimiento de premios / peligros que caen
            MoverPremios();
        }

        private void ActualizarEfectosTemporales()
        {
            if (ticksEfectoBarra > 0)
            {
                ticksEfectoBarra--;
                if (ticksEfectoBarra == 0)
                {
                    pcbBarra.Width = AnchoBarraNormal;
                    if (pcbBarra.Right > ClientSize.Width)
                    {
                        pcbBarra.Left = ClientSize.Width - pcbBarra.Width;
                    }
                    if (imgBarraNormal != null) pcbBarra.Image = imgBarraNormal;
                }
            }

            if (ticksBolaFuego > 0)
            {
                ticksBolaFuego--;
                if (ticksBolaFuego == 0 && imgPelotaNormal != null)
                {
                    pcbPelota.Image = imgPelotaNormal;
                }
            }
        }

        private void MoverPelota()
        {
            int limiteSuperior = pnlHud.Bottom;

            switch (direccion)
            {
                case 1:
                    if (pcbPelota.Top <= limiteSuperior)
                        direccion = 2;
                    else if (pcbPelota.Right >= ClientSize.Width)
                        direccion = 4;
                    else
                    {
                        pcbPelota.Top -= desplazamientoPelota;
                        pcbPelota.Left += desplazamientoPelota;
                    }
                    break;

                case 2:
                    if (pcbPelota.Right >= ClientSize.Width)
                        direccion = 3;
                    else
                    {
                        pcbPelota.Top += desplazamientoPelota;
                        pcbPelota.Left += desplazamientoPelota;
                    }
                    break;

                case 3:
                    if (pcbPelota.Left <= 0)
                        direccion = 2;
                    else
                    {
                        pcbPelota.Top += desplazamientoPelota;
                        pcbPelota.Left -= desplazamientoPelota;
                    }
                    break;

                case 4:
                    if (pcbPelota.Top <= limiteSuperior)
                        direccion = 3;
                    else if (pcbPelota.Left <= 0)
                        direccion = 1;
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
                PictureBox bloque = bloques[i];
                if (bloque.Visible && pcbDisparo.Bounds.IntersectsWith(bloque.Bounds))
                {
                    pcbDisparo.Visible = false;
                    GolpearBloque(bloque, false);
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

        private void GolpearBloque(PictureBox bloque, bool golpeFuego)
        {
            string estado = bloque.Tag.ToString();

            if (!golpeFuego && estado == "2")
            {
                // Bloque de madera: aguanta 2 golpes
                bloque.Tag = "1";
                if (imgMaderaRota != null) bloque.Image = imgMaderaRota;
                puntos += 5;
            }
            else
            {
                // Bloque destruido
                bloque.Visible = false;
                bloquesRestantes--;
                bloquesDestruidos++;
                puntos += 10;

                // 25% de probabilidad de soltar un premio o peligro
                if (aleatorio.Next(100) < 25)
                {
                    GenerarPremio(bloque.Left + bloque.Width / 2 - 12, bloque.Top);
                }
            }

            ActualizarHud();

            if (bloquesRestantes <= 0)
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
            premio.BackColor = Color.Transparent;

            switch (tipo)
            {
                case 0:
                    premio.Tag = "vida";
                    premio.Image = imgCorazon;
                    break;
                case 1:
                    premio.Tag = "bala";
                    premio.Image = imgBalaExtra;
                    break;
                case 2:
                    premio.Tag = "grande";
                    premio.Image = imgBarraMax;
                    premio.Size = new Size(34, 16);
                    break;
                case 3:
                    premio.Tag = "pequena";
                    premio.Image = imgBarraMin;
                    premio.Size = new Size(28, 16);
                    break;
                case 4:
                    premio.Tag = "fuego";
                    premio.Image = imgBolaFuego;
                    break;
                default:
                    premio.Tag = "calavera";
                    premio.Image = imgCalavera;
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
                    if (imgBarraMax != null) pcbBarra.Image = imgBarraMax;
                    ticksEfectoBarra = 500;
                    break;
                case "pequena":
                    pcbBarra.Width = 80;
                    if (imgBarraMin != null) pcbBarra.Image = imgBarraMin;
                    ticksEfectoBarra = 450;
                    break;
                case "fuego":
                    if (imgBolaFuego != null) pcbPelota.Image = imgBolaFuego;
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

            if (nivelActual < TotalNiveles)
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
            timerDireccionBola.Stop();

            lblResumenTitulo.Text = victoria ? "¡VICTORIA!" : "GAME OVER";
            lblResumenTitulo.ForeColor = victoria ? Color.Gold : Color.Tomato;
            lblResumenDatos.Text =
                "Puntuación final: " + puntos + "\n" +
                "Nivel alcanzado: " + nivelActual + " / " + TotalNiveles + "\n" +
                "Bloques destruidos: " + bloquesDestruidos + "\n" +
                "Power-ups recogidos: " + powerUpsRecogidos + "\n" +
                "Vidas perdidas: " + vidasPerdidas + "\n" +
                "Disparos realizados: " + disparosRealizados;

            pnlResumen.Visible = true;
            pnlResumen.BringToFront();
        }

        private void btnJugarDeNuevo_Click(object sender, EventArgs e)
        {
            IniciarPartida();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ColocarPelotaEnBarra()
        {
            pcbPelota.Left = pcbBarra.Left + (pcbBarra.Width - pcbPelota.Width) / 2;
            pcbPelota.Top = pcbBarra.Top - pcbPelota.Height;
        }

        private void Arkanoid_KeyDown(object sender, KeyEventArgs e)
        {
            if (partidaTerminada) return;

            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left)
            {
                moverIzquierda = true;
            }

            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right)
            {
                moverDerecha = true;
            }

            if (e.KeyCode == Keys.P)
            {
                enPausa = !enPausa;
                lblMensaje.Text = "JUEGO EN PAUSA\nPulsa P para continuar";
                lblMensaje.Visible = enPausa;
                if (enPausa) lblMensaje.BringToFront();
                return;
            }

            if (e.KeyCode == Keys.R)
            {
                IniciarPartida();
                return;
            }

            if (e.KeyCode == Keys.Space && !enPausa)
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
