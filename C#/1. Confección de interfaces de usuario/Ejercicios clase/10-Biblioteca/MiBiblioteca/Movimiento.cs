using System;

namespace MiBiblioteca
{
    public class Movimiento
    {
        public DateTime FechaMovimiento { get; set; }
        public string Tipo { get; set; } // "prestamo" o "devolucion"
        public string NombreUsuario { get; set; }
        public string DepartamentoUsuario { get; set; }
        public int IdLibro { get; set; }
        public string TituloLibro { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public bool EsNuevo { get; set; }

        public Movimiento(DateTime fechaMovimiento, string tipo, string nombreUsuario, string departamentoUsuario, int idLibro, string tituloLibro, DateTime? fechaDevolucion, bool esNuevo)
        {
            FechaMovimiento = fechaMovimiento;
            Tipo = tipo;
            NombreUsuario = nombreUsuario;
            DepartamentoUsuario = departamentoUsuario;
            IdLibro = idLibro;
            TituloLibro = tituloLibro;
            FechaDevolucion = fechaDevolucion;
            EsNuevo = esNuevo;
        }

        public string FormatoFichero()
        {
            if (Tipo == "prestamo" && FechaDevolucion.HasValue)
            {
                return "prestamo " + NombreUsuario + ", " + IdLibro + ", #" + FechaDevolucion.Value.ToString("d/M/yyyy") + "#";
            }
            return "devolucion " + IdLibro;
        }
    }
}
