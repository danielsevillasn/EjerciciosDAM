using System;

namespace MiBiblioteca
{
    public class Alumno : Persona
    {
        public Alumno(string nombre, string departamento, DateTime? fechaSancion = null)
            : base(nombre, departamento, fechaSancion)
        {
            Tipo = "Alumno";
        }

        public override DateTime CalcularFechaDevolucion(Libro libro)
        {
            int dias = libro.Ubicacion.Equals("Almacén", StringComparison.OrdinalIgnoreCase)
                || libro.Ubicacion.Equals("almacen", StringComparison.OrdinalIgnoreCase)
                ? 15
                : 10;
            return DateTime.Today.AddDays(dias);
        }

        public override DateTime CalcularSancion(DateTime fechaDevolucion)
        {
            if (DateTime.Today > fechaDevolucion.Date)
            {
                int retraso = (DateTime.Today - fechaDevolucion.Date).Days;
                DateTime nuevaSancion = DateTime.Today.AddDays(retraso * 7);
                FechaSancion = nuevaSancion;
                return nuevaSancion;
            }
            return DateTime.MinValue;
        }
    }
}
