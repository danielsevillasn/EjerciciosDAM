using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenAylenBien
{
    public class Proyecto
    {
        private string nombre;
        private List<Tarea> listaTareas;

        public Proyecto(List<Tarea> listaTareas, string nombre)
        {
            this.listaTareas = listaTareas;
            this.nombre = nombre;
        }

        public List<Tarea> ListaTareas { get => listaTareas; set => listaTareas = value; }
        public string Nombre { get => nombre; set => nombre = value; }
    }
}
