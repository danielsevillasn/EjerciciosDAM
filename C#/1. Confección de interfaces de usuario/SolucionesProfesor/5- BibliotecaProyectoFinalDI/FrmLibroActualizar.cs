using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaProyectoFinalDI
{
    public partial class FrmLibroActualizar : Form
    {
        internal FrmLibro f;
        internal String IdLibro;
        internal Libro Libro;
        public FrmLibroActualizar(FrmLibro f)
        {
            this.f = f;
            InitializeComponent();
        }
        public FrmLibroActualizar(FrmLibro f, String idLibro)
        {
            this.IdLibro = idLibro;
            this.f = f;
            InitializeComponent();
        }
        private void FrmLibroActualizar_Load(object sender, EventArgs e)
        {

            //En el caso que estemos modificando
            if (IdLibro != null)
            {
                foreach (Libro l in FrmPadre.ListaLibros)
                {
                    if (l.GetId().ToString().Equals(this.IdLibro))
                    {
                        this.Libro = l;
                    }
                }

                if (Libro.GetUbicacion().ToLower().Equals("sala"))
                {
                    RbtnSala.Checked = true;
                }
                else
                {
                    RbtnAlmacen.Checked = true;
                }
                TxtBoxId.Text = Libro.GetId().ToString();
                TxtBoxId.Enabled = false;
                TxtBoxTitulo.Text = Libro.GetTitulo();
                BtnAgregar.Text = "Guardar";
                f.ActualizarLibros();
            }
            
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (TxtBoxTitulo.Text.Trim().Equals("") || TxtBoxId.Text.Trim().Equals("") ||
               (!RbtnAlmacen.Checked && !RbtnSala.Checked))
            {
                MessageBox.Show("No puede dejar campos vacíos.", "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            else
            {
                //Dependiendo de si queremos modificar o añadir libros
                if (IdLibro != null) //Modificar libro
                {
                    Libro.SetTitulo(TxtBoxTitulo.Text);
                    if (RbtnAlmacen.Checked)
                    {
                        Libro.SetUbicacion("almacen");
                    }
                    else 
                    {
                        Libro.SetUbicacion("sala");
                    }
                    this.Close();
                    f.ActualizarLibros();
                }
                else //Añadir libro
                {
                    int tamanioListaPrevio = FrmPadre.ListaLibros.Count;
                    String ubicacion = "";
                    String titulo = "";
                    int id;
                    if (RbtnAlmacen.Checked)
                    {
                        ubicacion = "almacen";
                    }
                    else
                    {
                        ubicacion = "sala";
                    }
                    titulo = TxtBoxTitulo.Text.Trim();
                    id = (Convert.ToInt32(TxtBoxId.Text.Trim()));
                    Libro l = new Libro(ubicacion,titulo,id);
                    //Comparamos tamaños de la lista para saber si se ha añadido correctamente
                    if (tamanioListaPrevio == FrmPadre.ListaLibros.Count)
                    {
                        MessageBox.Show("No se ha podido añadir el usuario porque ya existía el nombre.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    //Actualizamos el ListView
                    f.ActualizarLibros();
                    //Cerramos el formulario
                    this.Close();
                }

            }
        }
    }
}
