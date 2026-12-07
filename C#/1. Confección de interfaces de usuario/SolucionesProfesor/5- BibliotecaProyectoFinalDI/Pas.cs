using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaProyectoFinalDI
{
    class Pas : Persona
    {
        //Constructor
        public Pas(String nombre, String departamento)
            : base(nombre, departamento)
        {
            base.SetTipo("Pas");
            
        }

      


        //Métodos sobreescritos de la clase Persona
        public override DateTime CalcularFechaDevolucion(Libro libro)
        {
            Fecha fechaDevolucion = new Fecha(DateTime.Now);
            //Para Pas 15 días en ambos casos
            fechaDevolucion.AddDays(15);
            return fechaDevolucion.GetDate();
        }

        public override void CalcularSancion(Fecha fechaDevolucion)
        {
            Fecha hoy = new Fecha(DateTime.Now);
            if (hoy.After(fechaDevolucion))
            {
                int diasDiferencia = Fecha.SubstractDates(hoy, fechaDevolucion) * 3;
                Fecha fechaSancion = new Fecha(DateTime.Now);
                fechaSancion.AddDays(diasDiferencia);
                SetFechaSancion(fechaSancion);
            }
            
        }
    }
}
