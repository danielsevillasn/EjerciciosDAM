using System;

namespace MiBiblioteca
{
    public class Profesor : Persona
    {
        public Profesor(string nombre, string departamento, DateTime? fechaSancion = null)
            : base(nombre, departamento, fechaSancion)
        {
            Tipo = "Profesor";
        }

        public override DateTime CalcularFechaDevolucion(Libro libro)
        {
            int dias = libro.Ubicacion.Equals("Almacén", StringComparison.OrdinalIgnoreCase)
                || libro.Ubicacion.Equals("almacen", StringComparison.OrdinalIgnoreCase)
                ? 45
                : 30;
            return DateTime.Today.AddDays(dias);
        }

        public override DateTime CalcularSancion(DateTime fechaDevolucion)
        {
            if (DateTime.Today > fechaDevolucion.Date)
            {
                int retraso = (DateTime.Today - fechaDevolucion.Date).Days;
                DateTime nuevaSancion = DateTime.Today.AddDays(retraso * 2);
                FechaSancion = nuevaSancion;
                return nuevaSancion;
            }
            return DateTime.MinValue;
        }
    }
}
