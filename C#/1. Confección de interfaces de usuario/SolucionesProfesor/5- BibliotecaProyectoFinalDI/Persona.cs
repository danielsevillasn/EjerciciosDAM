using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaProyectoFinalDI
{

    abstract class Persona : IUsuario
    {
        //Atributos de clase
        private String Tipo;
        private String Nombre;
        private String Departamento;
        private Fecha FechaSancion;

        //Constructores
        public Persona(String nombre, String departamento)
        {
            this.Nombre = nombre;
            this.Departamento = departamento;

            //Recorremos la lista para comprobar que no se repitan
            bool contiene = false;
            foreach (Persona p in FrmPadre.ListaPersonas)
            {
                if (p.Equals(this))
                {
                    contiene = true;                    
                }
            }

            //Si no se repite, lo añade
            if (!contiene)
            {
                FrmPadre.ListaPersonas.Add(this);
            }
            
            
        }



        public Persona() { }

        //Getters y Setter
        public String GetTipo()
        {
            return this.Tipo;
        }

        public void SetTipo(String tipo)
        {
            this.Tipo = tipo;
        }

        public String GetNombre()
        {
            return this.Nombre;
        }

        public void SetNombre(String nombre)
        {
            this.Nombre = nombre;
        }

        public String GetDepartamento()
        {
            return this.Departamento;
        }

        public void SetDepartamento(String departamento)
        {
            this.Departamento = departamento;
        }

        public Fecha GetFechaSancion()
        {
            return this.FechaSancion;
        }

        public void SetFechaSancion(Fecha fechaSancion)
        {
            this.FechaSancion = fechaSancion;
        }


        //Métodos implementados por la interfaz
        public abstract DateTime CalcularFechaDevolucion(Libro b);


        public abstract void CalcularSancion(Fecha fechaDevolucion);


        //Método Equals
        public Boolean Equals(Object obj)
        {
            if (typeof(Persona).IsInstanceOfType(obj))
            {
                Persona aux = (Persona)obj;
                return this.Nombre.ToLower().Equals(aux.GetNombre().ToLower());
            }
            else
            {
                return false;
            }
            
        }


        //Método ToString()

        public override String ToString()
        {
            String cadena;
            if (FechaSancion != null)
            {
                cadena = Tipo + " " + Nombre + ", " + Departamento + ", #" + FechaSancion + "#";
            }
            else
            {
                cadena = Tipo + " " + Nombre + ", " + Departamento;
            }

            return cadena;
        }
        
    }
}
