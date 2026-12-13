using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace Arkanoid
{
    internal class GestorRecursos
    {
        public Image Ladrillo { get; private set; }
        public Image Madera { get; private set; }
        public Image MaderaRota { get; private set; }
        public Image BarraNormal { get; private set; }
        public Image BarraMax { get; private set; }
        public Image BarraMin { get; private set; }
        public Image PelotaNormal { get; private set; }
        public Image BolaFuego { get; private set; }
        public Image Bala { get; private set; }
        public Image BalaExtra { get; private set; }
        public Image Corazon { get; private set; }
        public Image Calavera { get; private set; }
        public Image Logo { get; private set; }

        public void CargarTodas(Color colorFondoJuego)
        {
            Ladrillo = CargarImagen("ladrillo.jpg", 46, 32, Color.Empty);
            Madera = CargarImagen("madera.png", 46, 32, colorFondoJuego);
            MaderaRota = CargarImagen("maderarota.png", 46, 32, colorFondoJuego);
            BarraNormal = CargarImagen("barra.png", 116, 22, colorFondoJuego);
            BarraMax = CargarImagen("barramax.png", 156, 22, colorFondoJuego);
            BarraMin = CargarImagen("barramin.png", 80, 22, colorFondoJuego);
            PelotaNormal = CargarImagen("pelota.png", 22, 22, colorFondoJuego);
            BolaFuego = CargarImagen("bolafuego.png", 22, 22, colorFondoJuego);
            Bala = CargarImagen("bala.png", 14, 24, colorFondoJuego);
            BalaExtra = CargarImagen("balaextra.png", 24, 24, colorFondoJuego);
            Corazon = CargarImagen("corazon.png", 24, 24, Color.Empty);
            Calavera = CargarImagen("calavera.png", 24, 24, colorFondoJuego);
            Logo = CargarImagen("logo.jpg", 64, 64, Color.Empty);
        }

        // Redimensiona con suavizado de alta calidad y opcionalmente pinta el fondo sólido para evitar parpadeo en movimiento
        private Image CargarImagen(string nombreArchivo, int ancho, int alto, Color fondoSolido)
        {
            string ruta = Path.Combine(Application.StartupPath, "Resources", nombreArchivo);
            if (!File.Exists(ruta)) return null;

            using (Image original = Image.FromFile(ruta))
            {
                Bitmap destino = new Bitmap(ancho, alto);
                using (Graphics g = Graphics.FromImage(destino))
                {
                    if (fondoSolido != Color.Empty)
                    {
                        g.Clear(fondoSolido);
                    }
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.DrawImage(original, 0, 0, ancho, alto);
                }
                return destino;
            }
        }
    }
}
