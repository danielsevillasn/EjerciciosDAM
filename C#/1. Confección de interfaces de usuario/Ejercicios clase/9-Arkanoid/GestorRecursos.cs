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
            BarraNormal = CargarImagen("barra.jpg", 116, 22, colorFondoJuego);
            BarraMax = CargarImagen("barramax.jpg", 156, 22, colorFondoJuego);
            BarraMin = CargarImagen("barramin.jpg", 80, 22, colorFondoJuego);
            PelotaNormal = CargarImagen("pelota.jpg", 22, 22, colorFondoJuego);
            BolaFuego = CargarImagen("bolafuego.jpg", 22, 22, colorFondoJuego);
            Bala = CargarImagen("bala.jpg", 14, 24, colorFondoJuego);
            BalaExtra = CargarImagen("balaextra.jpg", 24, 24, colorFondoJuego);
            Corazon = CargarImagen("corazon.jpg", 24, 24, Color.Empty);
            Calavera = CargarImagen("calavera.jpg", 24, 24, colorFondoJuego);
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
