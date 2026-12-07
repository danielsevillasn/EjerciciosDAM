using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaProyectoFinalDI
{
    class Profesor : Persona
    {
        //Constructor
        public Profesor( String nombre, String departamento)
            : base( nombre, departamento)
        {
            base.SetTipo("Profesor");
            
        }

        


        //Métodos sobreescritos de la clase Persona
        public override DateTime CalcularFechaDevolucion(Libro libro)
        {
            Fecha fechaDevolucion = new Fecha(DateTime.Now);
            //Dependiendo de si esta en sala o almacen
            if (libro.GetUbicacion().Equals("almacen"))
            {
                fechaDevolucion.AddDays(45);
            }
            else
            {
                fechaDevolucion.AddDays(30);
            }

            return fechaDevolucion.GetDate();
        }

        public override void CalcularSancion(Fecha fechaDevolucion)
        {
            Fecha hoy = new Fecha(DateTime.Now);
            if (hoy.After(fechaDevolucion))
            {
                int diasDiferencia = Fecha.SubstractDates(hoy, fechaDevolucion) * 2;
                Fecha fechaSancion = new Fecha(DateTime.Now);
                fechaSancion.AddDays(diasDiferencia);
                SetFechaSancion(fechaSancion);
            }

            
        }
    }
}
