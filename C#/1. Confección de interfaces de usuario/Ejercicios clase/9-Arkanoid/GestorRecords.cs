using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Arkanoid
{
    internal class RecordPartida
    {
        public string Nombre { get; set; }
        public int Puntos { get; set; }
        public int Nivel { get; set; }

        public RecordPartida(string nombre, int puntos, int nivel)
        {
            Nombre = nombre;
            Puntos = puntos;
            Nivel = nivel;
        }
    }

    internal class GestorRecords
    {
        private readonly string rutaFichero;
        private readonly List<RecordPartida> records = new List<RecordPartida>();

        public GestorRecords()
        {
            rutaFichero = Path.Combine(Application.StartupPath, "records.txt");
        }

        public void Cargar()
        {
            records.Clear();
            if (!File.Exists(rutaFichero)) return;

            string[] lineas = File.ReadAllLines(rutaFichero);
            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;
                string[] partes = linea.Split('#');
                if (partes.Length >= 3)
                {
                    int pts;
                    int niv;
                    if (int.TryParse(partes[1], out pts) && int.TryParse(partes[2], out niv))
                    {
                        records.Add(new RecordPartida(partes[0], pts, niv));
                    }
                }
            }
            OrdenarYRecortar();
        }

        public void AgregarYGuardar(string nombre, int puntos, int nivel)
        {
            string nombreLimpio = nombre.Trim().Replace("#", "");
            if (string.IsNullOrEmpty(nombreLimpio))
            {
                nombreLimpio = "Jugador";
            }

            records.Add(new RecordPartida(nombreLimpio, puntos, nivel));
            OrdenarYRecortar();

            List<string> lineas = new List<string>();
            foreach (RecordPartida r in records)
            {
                lineas.Add(r.Nombre + "#" + r.Puntos + "#" + r.Nivel);
            }
            File.WriteAllLines(rutaFichero, lineas.ToArray());
        }

        public string ObtenerTextoTop5()
        {
            string texto = "TOP 5 RÉCORDS\n";
            if (records.Count == 0)
            {
                return texto + "Aún no hay puntuaciones guardadas.";
            }

            for (int i = 0; i < records.Count; i++)
            {
                RecordPartida r = records[i];
                texto += (i + 1) + ". " + r.Nombre.PadRight(14) + " " + r.Puntos.ToString().PadLeft(5) + " pts (Niv " + r.Nivel + ")\n";
            }
            return texto;
        }

        private void OrdenarYRecortar()
        {
            for (int i = 0; i < records.Count - 1; i++)
            {
                for (int j = i + 1; j < records.Count; j++)
                {
                    if (records[j].Puntos > records[i].Puntos)
                    {
                        RecordPartida aux = records[i];
                        records[i] = records[j];
                        records[j] = aux;
                    }
                }
            }

            while (records.Count > 5)
            {
                records.RemoveAt(records.Count - 1);
            }
        }
    }
}
