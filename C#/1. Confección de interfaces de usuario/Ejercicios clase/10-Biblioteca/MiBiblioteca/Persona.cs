using System;

namespace MiBiblioteca
{
    public abstract class Persona : IUsuario
    {
        public string Tipo { get; protected set; }
        public string Nombre { get; set; }
        public string Departamento { get; set; }
        public DateTime? FechaSancion { get; set; }

        protected Persona(string nombre, string departamento, DateTime? fechaSancion = null)
        {
            Nombre = nombre.Trim();
            Departamento = departamento.Trim();
            FechaSancion = fechaSancion;
        }

        public bool EstaSancionado()
        {
            return FechaSancion.HasValue && FechaSancion.Value.Date >= DateTime.Today;
        }

        public abstract DateTime CalcularFechaDevolucion(Libro libro);
        public abstract DateTime CalcularSancion(DateTime fechaDevolucion);

        public string FormatoFichero()
        {
            string linea = Tipo.ToLower() + " " + Nombre + ", " + Departamento;
            if (FechaSancion.HasValue)
            {
                linea += ", #" + FechaSancion.Value.ToString("d/M/yyyy") + "#";
            }
            return linea;
        }

        public override string ToString()
        {
            return Nombre + " (" + Tipo + " - " + Departamento + ")";
        }
    }
}
