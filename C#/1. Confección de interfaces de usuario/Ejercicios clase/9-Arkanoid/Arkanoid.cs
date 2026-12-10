using System;
using System.Windows.Forms;

namespace Arkanoid
{
    public partial class Arkanoid : Form
    {
        private int direccion = 1;
        private int desplazamientoPelota = 5;
        private int desplazamientoBarra = 15;

        private int vidas = 3;
        private int puntos = 0;
        private int disparos = 3;
        private int bloquesRestantes = 28;
        private bool enJuego = false;

        public Arkanoid()
        {
            InitializeComponent();
        }

        private void Arkanoid_Load(object sender, EventArgs e)
        {
            ColocarPelotaEnBarra();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!enJuego)
            {
                ColocarPelotaEnBarra();
                return;
            }

            // 1. Movimiento de la pelota (1: Arr-Der, 2: Aba-Der, 3: Aba-Izq, 4: Arr-Izq)
            switch (direccion)
            {
                case 1:
                    if (pcbPelota.Top <= 0)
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
                    if (pcbPelota.Top <= 0)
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

            // 2. Rebote con la barra
            if ((direccion == 2 || direccion == 3) && pcbPelota.Bounds.IntersectsWith(pcbBarra.Bounds))
            {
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

            // 4. Colisión de la pelota con los bloques (Tag = "1" o "2")
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox && c.Visible && c.Tag != null && pcbPelota.Bounds.IntersectsWith(c.Bounds))
                {
                    if (direccion == 1) direccion = 2;
                    else if (direccion == 2) direccion = 1;
                    else if (direccion == 3) direccion = 4;
                    else if (direccion == 4) direccion = 3;

                    GolpearBloque((PictureBox)c);
                    break;
                }
            }

            // 5. Movimiento del disparo hacia arriba
            if (pcbDisparo.Visible)
            {
                pcbDisparo.Top -= 10;

                if (pcbDisparo.Top <= 0)
                {
                    pcbDisparo.Visible = false;
                }
                else
                {
                    foreach (Control c in this.Controls)
                    {
                        if (c is PictureBox && c.Visible && c.Tag != null && pcbDisparo.Bounds.IntersectsWith(c.Bounds))
                        {
                            pcbDisparo.Visible = false;
                            GolpearBloque((PictureBox)c);
                            break;
                        }
                    }
                }
            }
        }

        private void GolpearBloque(PictureBox bloque)
        {
            if (bloque.Tag.ToString() == "2")
            {
                // Bloque de piedra: aguanta 2 golpes
                bloque.Tag = "1";
                if (pcbBloqueRoto.Image != null)
                    bloque.Image = pcbBloqueRoto.Image;
                puntos += 5;
            }
            else
            {
                // Bloque destruido
                bloque.Visible = false;
                bloquesRestantes--;
                puntos += 10;
            }

            lblPuntos.Text = puntos.ToString();

            if (bloquesRestantes <= 0)
            {
                timerDireccionBola.Stop();
                MessageBox.Show("¡Nivel completado! Puntuación: " + puntos);
            }
        }

        private void PerderVida()
        {
            vidas--;
            pcbVida3.Visible = (vidas >= 3);
            pcbVida2.Visible = (vidas >= 2);
            pcbVida1.Visible = (vidas >= 1);

            if (vidas <= 0)
            {
                timerDireccionBola.Stop();
                MessageBox.Show("Game Over. Puntuación final: " + puntos);
            }
            else
            {
                enJuego = false;
                ColocarPelotaEnBarra();
            }
        }

        private void ColocarPelotaEnBarra()
        {
            pcbPelota.Left = pcbBarra.Left + (pcbBarra.Width - pcbPelota.Width) / 2;
            pcbPelota.Top = pcbBarra.Top - pcbPelota.Height;
        }

        private void Arkanoid_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.A || e.KeyCode == Keys.Left) && pcbBarra.Left > 0)
            {
                pcbBarra.Left -= desplazamientoBarra;
            }

            if ((e.KeyCode == Keys.D || e.KeyCode == Keys.Right) && pcbBarra.Right < ClientSize.Width)
            {
                pcbBarra.Left += desplazamientoBarra;
            }

            if (e.KeyCode == Keys.Space)
            {
                if (!enJuego)
                {
                    enJuego = true;
                    direccion = 1;
                }
                else if (disparos > 0 && !pcbDisparo.Visible)
                {
                    disparos--;
                    lblDisparos.Text = "x" + disparos;
                    pcbDisparo.Left = pcbBarra.Left + (pcbBarra.Width - pcbDisparo.Width) / 2;
                    pcbDisparo.Top = pcbBarra.Top - pcbDisparo.Height;
                    pcbDisparo.Visible = true;
                }
            }
        }
    }
}