using System;

namespace MiBiblioteca
{
    public interface IUsuario
    {
        DateTime CalcularFechaDevolucion(Libro libro);
        DateTime CalcularSancion(DateTime fechaDevolucion);
    }
}
