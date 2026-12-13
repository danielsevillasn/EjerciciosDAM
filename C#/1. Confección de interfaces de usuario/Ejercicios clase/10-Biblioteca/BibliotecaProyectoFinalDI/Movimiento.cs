using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaProyectoFinalDI
{
    class Movimiento
    {
        //Atributos de clase
        private String Tipo;
        private Persona Usuario;
        private Libro Libro;
        private Fecha FechaDevolucion;

        //Getters y Setters
        public String GetTipo()
        {
            return this.Tipo;
        }

        public void SetTipo(String tipo)
        {
            this.Tipo = tipo;
        }
        public Persona GetUsuario()
        {
            return this.Usuario;
        }

        public void SetUsuario(Persona usuario)
        {
            this.Usuario = usuario;
        }
        public Libro GetLibro()
        {
            return this.Libro;
        }

        public void SetLibro(Libro libro)
        {
            this.Libro = libro;
        }

        public Fecha GetFechaDevolucion()
        {
            return this.FechaDevolucion;
        }

        public void SetFechaDevolucion(Fecha fechaDevolucion)
        {
            this.FechaDevolucion = fechaDevolucion;
        }

        //Constructores
        public Movimiento() { }

        public Movimiento(string tipo, Persona usuario, Libro libro)
        {
            Tipo = tipo;
            Usuario = usuario;
            Libro = libro;
        }

        public Movimiento(String tipo, String nombreUsuario, String idLibro)
        {
            
            this.Tipo = tipo;
            bool encontrado = false;
            int i = 0;
            do
            {
                if (FrmPadre.ListaPersonas[i].GetNombre().Equals(nombreUsuario))
                {
                    this.Usuario = FrmPadre.ListaPersonas[i];
                    encontrado = true;
                }
                i++;
                
            } while (!encontrado);
            encontrado = false;
            i = 0;
            
            do
            {
                if (FrmPadre.ListaLibros[i].GetId().ToString().Equals(idLibro))
                {
                    this.Libro = FrmPadre.ListaLibros[i];
                    encontrado = true;
                }
                i++;

            } while (!encontrado);
        }

        //Métodos públicos
        public void ProcesarPrestamo()
        {
            Fecha fechaDevolucion = new Fecha(Usuario.CalcularFechaDevolucion(Libro));
            String cadena = Tipo.ToLower() + ", " + Usuario.GetNombre() + ", " + Libro.GetId() + ", #" + fechaDevolucion.ToString() + "#";
            // ADD CADENA TO FORM1 LIST
            FrmPadre.ListaRegistros.Add(cadena);
            this.FechaDevolucion = fechaDevolucion;
            //this.Libro.SetAlquilado(true);
            foreach (Libro l in FrmPadre.ListaLibros)
            {
                if (l.GetId() == this.Libro.GetId())
                {
                    this.Libro.SetAlquilado(true);
                }
            }
            //Añadimos los datos nuevos a nuestras listas
            FrmPadre.ListaMovimientos.Add(this);
        }
        //Para prestamos ya instanciados en otros dias
        public void ProcesarPrestamo(Fecha fechaOriginal)
        {
            this.FechaDevolucion = fechaOriginal;
            String cadena = Tipo.ToLower() + ", " + Usuario.GetNombre() + ", " + Libro.GetId() + ", #" + FechaDevolucion.ToString() + "#";
            // ADD CADENA TO FORM1 LIST
            FrmPadre.ListaRegistros.Add(cadena);
            //this.Libro.SetAlquilado(true);
            foreach (Libro l in FrmPadre.ListaLibros)
            {
                if (l.GetId() == this.Libro.GetId())
                {
                    this.Libro.SetAlquilado(true);
                }
            }
            //Añadimos los datos nuevos a nuestras listas
            FrmPadre.ListaMovimientos.Add(this);
        }
        public void ProcesarDevolucion()
        {
            Fecha fechaDevuelto = new Fecha(DateTime.Now);
            String cadena = "devolucion, " + Usuario.GetNombre() + ", " + Libro.GetId() + ", #" + fechaDevuelto.ToString() + "#";
            Usuario.CalcularSancion(this.FechaDevolucion);
            FrmPadre.ListaRegistros.Add(cadena);
            this.FechaDevolucion = fechaDevuelto;
            //this.Libro.SetAlquilado(false);
            foreach (Libro l in FrmPadre.ListaLibros)
            {
                if (l.GetId() == this.Libro.GetId())
                {
                    this.Libro.SetAlquilado(false);
                }
            }
            this.Tipo = "devolucion";
        }

        //Para prestamos ya instanciados
        public void ProcesarDevolucion(Fecha fechaOriginal)
        {
            Fecha fechaDevuelto = fechaOriginal;
            String cadena = "devolucion, " + Usuario.GetNombre() + ", " + Libro.GetId() + ", #" + fechaDevuelto.ToString() + "#";
            Usuario.CalcularSancion(this.FechaDevolucion);
            FrmPadre.ListaRegistros.Add(cadena);
            FechaDevolucion = fechaDevuelto;
            //this.Libro.SetAlquilado(false);
            foreach(Libro l in FrmPadre.ListaLibros)
            {
                if(l.GetId() == this.Libro.GetId())
                {
                    this.Libro.SetAlquilado(false);
                }
            }
            this.Tipo = "devolucion";
        }

        //ToString()
        public override string ToString()
        {
            return this.Tipo + ", " + this.Usuario.GetNombre() + ", " + this.Libro.GetId() + ", #" + this.FechaDevolucion.ToString() + "#";
        }

    }
}
