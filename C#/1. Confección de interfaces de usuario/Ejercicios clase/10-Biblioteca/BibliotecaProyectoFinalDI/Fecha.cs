using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaProyectoFinalDI
{
    class Fecha
    {
        //Atributos
        private int Dia;
        private int Mes;
        private int Anio;
        private DateTime FechaDate;

        //Constructor
        public Fecha(int dia, int mes, int anio)
        {
            this.FechaDate = DateTime.Parse(dia + "/" + mes + "/" + anio);
            ActualizarValores();

        }
        public Fecha(DateTime dt)
        {
            this.FechaDate = dt;
            ActualizarValores();
        }
        //Getters y Setters
        public int GetDia()
        {
            return this.Dia;
        }
        public int GetMes()
        {
            return this.Mes;
        }
        public int GetAnio()
        {
            return this.Anio;
        }

        public DateTime GetDate()
        {
            return this.FechaDate;
        }

        public void SetDate(DateTime fecha)
        {
            this.FechaDate = fecha;
            ActualizarValores();
        }


        //Métodos públicos de la clase

        public void AddDays(int i)
        {
            this.FechaDate = this.FechaDate.AddDays(i);
            ActualizarValores();
        }

        public Boolean Before(Fecha f)
        {
            return this.FechaDate.CompareTo(f.GetDate()) < 0 ? true : false;
        }

        public Boolean After(Fecha f)
        {
            return this.FechaDate.CompareTo(f.GetDate()) > 0 ? true : false;
        }

        //Método estático para restar fechas
        public static int SubstractDates(Fecha f1, Fecha f2)
        {
            TimeSpan ts = f1.GetDate() - f2.GetDate();
            return Math.Abs(ts.Days);
        }


        //Método ToString()
        public override String ToString()
        {
            return Dia + "/" + Mes + "/" + Anio;
        }

        private void ActualizarValores()
        {
            Dia = FechaDate.Day;
            Mes = FechaDate.Month;
            Anio = FechaDate.Year;
        }
    }
}
