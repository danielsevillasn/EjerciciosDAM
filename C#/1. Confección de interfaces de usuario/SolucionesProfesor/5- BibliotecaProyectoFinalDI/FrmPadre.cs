using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaProyectoFinalDI
{
    public partial class FrmPadre : Form
    {

        internal static List<String> ListaRegistros = new List<String>();
        internal static List<Movimiento> ListaMovimientos = new List<Movimiento>();
        internal static List<Libro> ListaLibros = new List<Libro>();
        internal static List<Persona> ListaPersonas = new List<Persona>();

        public FrmPadre()
        {
            InitializeComponent();
        }

        private void FrmPadre_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.IsMdiContainer = true;
            WindowState = FormWindowState.Maximized;
            CargarDatos();
            
        }

       


        private void CargarDatos()
        {
            //Leemos fichero libros.txt
            foreach (string linea in System.IO.File.ReadLines("libros.txt"))
            {
                String line = linea.Trim().Replace('\n', ' ').Trim();
                String[] lineaSplit = line.Split(',');
                String localizacion = lineaSplit[0].Substring(0, lineaSplit[0].IndexOf(" ")).Trim();
                String titulo = lineaSplit[0].Substring(lineaSplit[0].IndexOf(" ")).Trim();
                int numero = Convert.ToInt32(lineaSplit[1].Trim());
                bool alquilado = Convert.ToBoolean(lineaSplit[2].Trim());
                //Añadimos a la Listlibros
                Libro l = new Libro(localizacion, titulo, numero);
                l.SetAlquilado(alquilado);
            }
            Console.WriteLine("LEO DE FICHEROS :");
            foreach (Libro loo in FrmPadre.ListaLibros)
            {
                Console.WriteLine(loo);
            }



            //Leemos fichero usuarios.txt
            foreach (string linea in System.IO.File.ReadLines("usuarios.txt"))
            {
                String line = linea.Trim().Replace('\n', ' ').Trim();
                String[] lineaSplit = line.Split(',');
                String profesion = lineaSplit[0].Substring(0, lineaSplit[0].IndexOf(" ")).Trim();
                String nombre = lineaSplit[0].Substring(lineaSplit[0].IndexOf(" ")).Trim();
                String departamento = lineaSplit[1].Trim();
                String fecha = "";
                bool estaSancionado = false;
                if (lineaSplit.Length == 3)
                {
                    estaSancionado = true;
                    fecha = lineaSplit[2].Trim().Replace('#', ' ').Trim();
                }
                else
                {
                    estaSancionado = false;
                }
                Persona p = null;
                switch (profesion)
                {
                    case "Alumno":
                        p = new Alumno(nombre, departamento);
                        if (estaSancionado)
                            p.SetFechaSancion(new Fecha(DateTime.Parse(fecha)));
                        break;
                    case "Profesor":
                        p = new Profesor(nombre, departamento);
                        if (estaSancionado)
                            p.SetFechaSancion(new Fecha(DateTime.Parse(fecha)));
                        break;
                    case "Pas":
                        p = new Pas(nombre, departamento);
                        if (estaSancionado)
                            p.SetFechaSancion(new Fecha(DateTime.Parse(fecha)));
                        break;
                }
                //FrmPadre.ListaPersonas.Add(p);
            }



            //Leemos fichero transacciones.txt
            foreach (string linea in System.IO.File.ReadLines("transacciones.txt"))
            {
                String line = linea.Trim().Replace('\n', ' ').Trim();
                if (!line.Contains("fecha") && !line.Trim().Equals(""))
                {
                    String[] lineaSplit = line.Split(',');
                    String tipo = lineaSplit[0].Trim();
                    String nombre = lineaSplit[1].Trim();
                    String idLibro = lineaSplit[2].Trim();
                    String fecha = lineaSplit[3].Trim().Replace('#', ' ').Trim();
                    Movimiento m = new Movimiento(tipo, nombre, idLibro);

                    if (tipo.Equals("prestamo"))
                    {
                        m.ProcesarPrestamo(new Fecha(DateTime.Parse(fecha)));
                    }
                    else
                    {
                        foreach (Movimiento movimiento in ListaMovimientos)
                        {
                            if (movimiento.GetLibro().GetId() == Convert.ToInt32(idLibro) && movimiento.GetUsuario().GetNombre().Equals(nombre))
                            {
                                movimiento.ProcesarDevolucion(new Fecha(DateTime.Parse(fecha)));
                            }
                        }
                    }
                    m.SetFechaDevolucion(new Fecha(DateTime.Parse(fecha)));
                }

            }

        }

        private void DescargarDatos()
        {
            int i = 0;
            //Declaramos e inicializamos variables
            String cadenaPersonas = "", cadenaLibros = "", cadenaMovimientos = "";

            //Recorremos listas y establecemos variables
            foreach (Persona p in ListaPersonas)
            {

                if (i < ListaPersonas.Count - 1)
                    cadenaPersonas += p.ToString() + "\n";
                else
                    cadenaPersonas += p.ToString();
                i++;
            }
            i = 0;
            foreach (Libro l in ListaLibros)
            {
                if (i < ListaLibros.Count - 1)
                    cadenaLibros += l.ToString() + "\n";
                else
                    cadenaLibros += l.ToString();
                i++;
            }
            Console.WriteLine("IMPRIMIMOS LOS LIBROS ANTES DE SALIR JODER");
            foreach(Libro librooo in ListaLibros)
            {
                Console.WriteLine(librooo.ToString());
            }
            //Cogemos la fecha de hoy
            Fecha fechaDateHoy = new Fecha(DateTime.Now);
            String fechaHoy = "fecha " + fechaDateHoy.GetDia() + ", " + fechaDateHoy.GetMes() + ", " + fechaDateHoy.GetAnio();
            cadenaMovimientos = File.ReadAllText("transacciones.txt");
            cadenaMovimientos += (cadenaMovimientos.Contains(fechaHoy)) ? "" : fechaHoy + "\n";
            i = 0;
            foreach (String m in ListaRegistros)
            {
                if(m!= null)
                {
                    if (!cadenaMovimientos.Contains(m.Trim()))
                    {
                        if (i < ListaRegistros.Count - 1)
                            cadenaMovimientos += m + "\n";
                        else
                            cadenaMovimientos += m;
                    }
                }
                i++;
            }


            File.WriteAllLines("usuarios.txt", cadenaPersonas.Trim().Split('\n'), Encoding.Default);
            File.WriteAllLines("libros.txt", cadenaLibros.Trim().Split('\n'), Encoding.Default);
            File.WriteAllLines("transacciones.txt", cadenaMovimientos.Trim().Split('\n'), Encoding.Default);
        }

        private void ToolStripMenuUsuario_Click(object sender, EventArgs e)
        {
            bool encontrado = false;
            foreach(Form f in Application.OpenForms)
            {
                if (f.Name.Equals("FrmUsuario"))
                {
                    encontrado = true;
                    f.Show();
                    f.Activate();
                }
            }
            if (!encontrado)
            {
                FrmUsuario frmUsuario = new FrmUsuario();
                frmUsuario.MdiParent = this;
                frmUsuario.StartPosition = FormStartPosition.CenterScreen;
                frmUsuario.Show();
                frmUsuario.Activate();
            }
        }

        private void ToolStripMenuLibro_Click(object sender, EventArgs e)
        {
            bool encontrado = false;
            foreach (Form f in Application.OpenForms)
            {
                if (f.Name.Equals("FrmLibro"))
                {
                    encontrado = true;
                    f.Show();
                    f.Activate();
                }
            }
            if (!encontrado)
            {
                FrmLibro frmLibro = new FrmLibro();
                frmLibro.MdiParent = this;
                frmLibro.StartPosition = FormStartPosition.CenterScreen;
                frmLibro.Show();
                frmLibro.Activate();
            }
        }

        private void ToolStripMenuMovimiento_Click(object sender, EventArgs e)
        {
            bool encontrado = false;
            foreach (Form f in Application.OpenForms)
            {
                if (f.Name.Equals("FrmMovimiento"))
                {
                    encontrado = true;
                    f.Show();
                    f.Activate();
                }
            }
            if (!encontrado)
            {
                FrmMovimiento frmMovimiento = new FrmMovimiento();
                frmMovimiento.MdiParent = this;
                frmMovimiento.StartPosition = FormStartPosition.CenterScreen;
                frmMovimiento.Show();
                frmMovimiento.Activate();
            }
        }

        private void FrmPadre_FormClosing(object sender, FormClosingEventArgs e)
        {
            //Guardamos todos los datos de forma persistente en los ficheros
            DescargarDatos();
        }
    }
}
