using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaProyectoFinalDI
{
    class Alumno : Persona
    {
        //Constructor
        public Alumno( String nombre, String departamento)
            : base (nombre, departamento)
        {
            base.SetTipo("Alumno");
            
        }

        


        //Métodos sobreescritos de la clase Persona
        public override DateTime CalcularFechaDevolucion(Libro libro)
        {
            Fecha fechaDevolucion = new Fecha(DateTime.Now);
            
            //Dependiendo de si esta en sala o almacen
            if (libro.GetUbicacion().ToLower().Trim().Equals("almacen"))
            {
                fechaDevolucion.AddDays(15);
            }
            else
            {
                fechaDevolucion.AddDays(10);
            }

            return fechaDevolucion.GetDate();
        }

        public override void CalcularSancion(Fecha fechaDevolucion)
        {
            Fecha hoy = new Fecha(DateTime.Now);
            if (hoy.After(fechaDevolucion))
            {
                int diasDiferencia = Fecha.SubstractDates(hoy, fechaDevolucion) * 7;                
                Fecha fechaSancion = new Fecha(DateTime.Now);
                fechaSancion.AddDays(diasDiferencia);
                SetFechaSancion(fechaSancion);
            }
            
        }
    }
}
