using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenAylenBien
{
    public class Tarea
    {
        private string tareaN;
        private string asignado;
        private string fechalimite;
        private string estado;

        public Tarea(string tareaN, string asignado, string fechalimite, string estado)
        {
            this.tareaN = tareaN;
            this.asignado = asignado;
            this.fechalimite = fechalimite;
            this.estado = estado;
        }

        public string Estado { get => estado; set => estado = value; }
        public string Fechalimite { get => fechalimite; set => fechalimite = value; }
        public string Asignado { get => asignado; set => asignado = value; }
        public string TareaN { get => tareaN; set => tareaN = value; }
    }
}
