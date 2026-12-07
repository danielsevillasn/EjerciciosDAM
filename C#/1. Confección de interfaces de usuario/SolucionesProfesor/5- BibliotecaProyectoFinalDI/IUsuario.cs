using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaProyectoFinalDI
{
    interface IUsuario
    {
        DateTime CalcularFechaDevolucion(Libro libro);
        void CalcularSancion(Fecha fechaDevolucion);
    }
}
