using System.Drawing;
using System.Windows.Forms;

namespace Arkanoid
{
    internal class NivelArkanoid
    {
        public const int TotalNiveles = 3;

        public int[,] ObtenerMapa(int nivel)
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
                default:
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

        public PictureBox CrearBloque(int tipo, int x, int y, int ancho, int alto, GestorRecursos recursos, Color fondo)
        {
            PictureBox bloque = new PictureBox();
            bloque.Size = new Size(ancho, alto);
            bloque.Location = new Point(x, y);
            bloque.SizeMode = PictureBoxSizeMode.StretchImage;
            bloque.BackColor = fondo;

            if (tipo == 1)
            {
                bloque.Image = recursos.Ladrillo;
                bloque.Tag = "1";
            }
            else
            {
                bloque.Image = recursos.Madera;
                bloque.Tag = "2";
            }

            return bloque;
        }
    }
}
