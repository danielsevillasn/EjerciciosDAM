using System;

namespace MiBiblioteca
{
    public class Pas : Persona
    {
        public Pas(string nombre, string departamento, DateTime? fechaSancion = null)
            : base(nombre, departamento, fechaSancion)
        {
            Tipo = "Pas";
        }

        public override DateTime CalcularFechaDevolucion(Libro libro)
        {
            return DateTime.Today.AddDays(15);
        }

        public override DateTime CalcularSancion(DateTime fechaDevolucion)
        {
            if (DateTime.Today > fechaDevolucion.Date)
            {
                int retraso = (DateTime.Today - fechaDevolucion.Date).Days;
                DateTime nuevaSancion = DateTime.Today.AddDays(retraso * 3);
                FechaSancion = nuevaSancion;
                return nuevaSancion;
            }
            return DateTime.MinValue;
        }
    }
}
