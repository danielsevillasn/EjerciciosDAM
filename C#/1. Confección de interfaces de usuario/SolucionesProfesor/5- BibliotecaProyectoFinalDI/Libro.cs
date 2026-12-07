using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaProyectoFinalDI
{
    class Libro
    {
        //Atributos de clase
        private String Ubicacion;
        private String Titulo;
        private int Id;
        private bool Alquilado;

        //Getters y Setters
        public String GetUbicacion()
        {
            return this.Ubicacion;
        }

        public void SetUbicacion(String ubicacion)
        {
            this.Ubicacion = ubicacion;
        }

        public String GetTitulo()
        {
            return this.Titulo;
        }

        public void SetTitulo(String titulo)
        {
            this.Titulo = titulo;
        }

        public int GetId()
        {
            return this.Id;
        }

        public void SetId(int id)
        {
            this.Id = id;
        }

        public bool GetAlquilado()
        {
            return this.Alquilado;
        }

        public void SetAlquilado(bool alquilado)
        {
            this.Alquilado = alquilado;
        }

        //Constructores
        public Libro(string ubicacion, string titulo, int id)
        {
            Ubicacion = ubicacion.ToLower().Trim();
            Titulo = titulo;
            Id = id;
            Alquilado = false;
            //Recorremos la lista para comprobar que no se repitan
            bool contiene = false;
            foreach (Libro l in FrmPadre.ListaLibros)
            {
                if (l.GetId() == this.Id)
                {
                    contiene = true;
                }
            }
            if (!contiene)
            {
                //Añadimos el libro a nuestra lista
                FrmPadre.ListaLibros.Add(this);
            }
        }
        
        
        //ToString()
        public override String ToString()
        {
            return this.Ubicacion + " " + this.Titulo + ", " + this.Id + ", " + this.Alquilado.ToString().ToLower();
        }

    }
}
