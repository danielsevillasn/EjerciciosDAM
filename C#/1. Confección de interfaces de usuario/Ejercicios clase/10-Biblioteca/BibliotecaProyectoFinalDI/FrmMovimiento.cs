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
    public partial class FrmMovimiento : Form
    {
        
        public FrmMovimiento()
        {
            InitializeComponent();
        }

        private void FrmMovimiento_Load(object sender, EventArgs e)
        {
            //this.IsMdiContainer = true;
        }

        private void RbtNuevo_CheckedChanged(object sender, EventArgs e)
        {
            GboDevolucion.Visible = false;
            GboPrestamo.Visible = true;

            //Limpiamos los ListBox
            LboLibros.Items.Clear();
            LboUsuarios.Items.Clear();

            //Solo mostraremos los libros que no estén prestados y las personas que no estén sancionadas
            foreach (Libro paramLibro in FrmPadre.ListaLibros)
            {
                if (!paramLibro.GetAlquilado())
                {
                    LboLibros.Items.Add(paramLibro.GetTitulo() + ", " + paramLibro.GetId());
                }
            }
            foreach (Persona paramPersona in FrmPadre.ListaPersonas)
            {
                if (paramPersona.GetFechaSancion() == null)
                {
                    LboUsuarios.Items.Add(paramPersona.GetNombre());
                }
            }
        }

        private void RbtDevolucion_CheckedChanged(object sender, EventArgs e)
        {
            GboDevolucion.Visible = true;
            GboPrestamo.Visible = false;

            //Limpiamos el ListBox y el TextBox
            LboLibrosDevolucion.Items.Clear();
            TxtTenedorLibro.Text = "";

            //Solo mostramos libros si estan alquilados
            foreach (Libro paramLibro in FrmPadre.ListaLibros)
            {
                if (paramLibro.GetAlquilado())
                {
                    LboLibrosDevolucion.Items.Add(paramLibro.GetTitulo() + ", " + paramLibro.GetId());
                }
            }
        }

        private void BtnAniadirMovimiento_Click(object sender, EventArgs e)
        {
            if (RbtNuevo.Checked)
            {
                try
                {
                    //Intentamos procesar el prestamo y en caso de que no sea posible se le solicita al usuario comprobar que todos los datos son correctos
                    //Primero necesitamos encontrar la persona con el nombre seleccionado y el libro con el nombre seleccionado
                    bool encontradoPersona = false;
                    bool encontradoLibro = false;
                    int iPersona = 0, iLibro = 0;
                    while (!encontradoPersona)
                    {
                        if (FrmPadre.ListaPersonas[iPersona].GetNombre().Equals(LboUsuarios.SelectedItem.ToString()))
                        {
                            encontradoPersona = true;
                        }
                        else
                        {
                            iPersona++;
                        }
                    }
                    while (!encontradoLibro)
                    {
                        String idAux = LboLibros.SelectedItem.ToString().Substring(LboLibros.SelectedItem.ToString().IndexOf(',')+1).Trim();
                        int id = Convert.ToInt32(idAux);
                        if (FrmPadre.ListaLibros[iLibro].GetId() == id)
                        {
                            encontradoLibro = true;
                        }
                        else
                        {
                            iLibro++;
                        }
                    }

                    //Tenemos el libro y persona
                    Libro l = FrmPadre.ListaLibros[iLibro];
                    Persona p = FrmPadre.ListaPersonas[iPersona];
                    Movimiento m = new Movimiento("prestamo", p, l);
                    m.ProcesarPrestamo();
                    Console.WriteLine(FrmPadre.ListaMovimientos[FrmPadre.ListaMovimientos.Count - 1].ToString());
                    MessageBox.Show("Préstamo procesado", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //Despues de procesar el prestamo volvemos a establecer los listbox solo con los datos disponibles tras el prestamo
                    this.RbtNuevo_CheckedChanged(null, null);
                }
                catch (Exception exc)
                {
                    MessageBox.Show("Compruebe que todos los datos son correctos", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            } else if (RbtDevolucion.Checked)
            {
                try
                {
                    //Intentamos procesar el prestamo y en caso de que no sea posible se le solicita al usuario comprobar que todos los datos son correctos
                    //Primero necesitamos encontrar la persona con el nombre seleccionado y el libro con el nombre seleccionado
                    bool encontradoPersona = false;
                    bool encontradoLibro = false;
                    int iPersona = 0, iLibro = 0;
                    Movimiento movimientoBuscado = null;

                    int id = Convert.ToInt32(LboLibrosDevolucion.SelectedItem.ToString().Substring(LboLibrosDevolucion.SelectedItem.ToString().IndexOf(',') + 1).Trim());

                    foreach (Movimiento m in FrmPadre.ListaMovimientos)
                    {
                        if(m.GetUsuario().GetNombre().Equals(TxtTenedorLibro.Text.ToString()) && m.GetLibro().GetId() ==id && m.GetTipo().Trim().ToLower().Equals("prestamo"))
                        {
                            movimientoBuscado = m;
                            
                        }
                    }
                    movimientoBuscado.ProcesarDevolucion();
                    MessageBox.Show("Devolucion procesada "+movimientoBuscado.ToString(), "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //Despues de procesar la devolucion volvemos a establecer el listbox solo con los datos disponibles tras la devolucion
                    this.RbtDevolucion_CheckedChanged(null, null);
                }
                catch (Exception exc)
                {
                    MessageBox.Show("Compruebe que todos los datos son correctos", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
           
        }

        private void LboLibrosDevolucion_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Buscamos el ultimo movimiento con ese libro presente en nuestra lista movimientos
            Movimiento m = null;
            String idAux;
            int id;
            for (int i = 0; i < FrmPadre.ListaMovimientos.Count; i++)
            {
                idAux = LboLibrosDevolucion.SelectedItem.ToString().Substring(LboLibrosDevolucion.SelectedItem.ToString().IndexOf(',')+1).Trim();
                id = Convert.ToInt32(idAux);
                if (FrmPadre.ListaMovimientos[i].GetLibro().GetId() == id)
                {
                    m = FrmPadre.ListaMovimientos[i];
                    
                }

            }
            TxtTenedorLibro.Text = m.GetUsuario().GetNombre();
        }

        private void RbtBusqueda_CheckedChanged(object sender, EventArgs e)
        {

            foreach(Movimiento m in FrmPadre.ListaMovimientos)
            {
                Console.WriteLine(m.ToString());
            }


            bool encontrado = false;
            foreach (Form f in Application.OpenForms)
            {
                if (f.Name.Equals("FrmBusqueda"))
                {
                    encontrado = true;
                    f.Show();
                    f.Activate();
                }
            }
            if (!encontrado)
            {
                FrmBusqueda frmBusqueda = new FrmBusqueda();
                frmBusqueda.StartPosition = FormStartPosition.CenterScreen;
                //frmBusqueda.MdiParent = this;
                frmBusqueda.ShowDialog();
                frmBusqueda.Activate();
            }
        }
    }
}
