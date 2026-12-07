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
    public partial class FrmLibro : Form
    {
        public FrmLibro()
        {
            InitializeComponent();
        }

        private void FrmLibro_Load(object sender, EventArgs e)
        {
            ActualizarLibros();
            Console.WriteLine("QUE ESTA PASANDO :");
            foreach(Libro loo in FrmPadre.ListaLibros)
            {
                Console.WriteLine(loo);
            }
        }


        public void ActualizarLibros()
        {
            //Vaciamos ListView libros
            ListViewLibros.Items.Clear();
            //Recorremos ListaPersonas para actualizar valores
            foreach (Libro l in FrmPadre.ListaLibros)
            {
                ListViewItem item = ListViewLibros.Items.Add(l.GetUbicacion());
                item.SubItems.Add(l.GetTitulo());
                item.SubItems.Add(l.GetId().ToString());
                if (l.GetAlquilado())
                {
                    item.SubItems.Add("SI");
                    item.BackColor = Color.FromArgb(255, 162, 162);
                }
                else
                {
                    item.SubItems.Add("NO");
                    item.BackColor = Color.FromArgb(180, 255, 140);

                }

            }
        }

        private void TxtBoxBusqueda_TextChanged(object sender, EventArgs e)
        {
            //Limpiamos el ListView cada vez que se filtra
            ListViewLibros.Items.Clear();
            //Filtramos ListView por el texto que hay escrito en el TextBox
            foreach (Libro l in FrmPadre.ListaLibros)
            {
                ListViewLibros.View = View.Details;

                //Si el nombre del libro contiene el texto del TextBox
                if (l.GetTitulo().ToLower().Contains(TxtBoxBusqueda.Text.Trim().ToLower()) ||
                    l.GetId().ToString().ToLower().Contains(TxtBoxBusqueda.Text.Trim().ToLower()) ||
                    l.GetUbicacion().ToLower().Contains(TxtBoxBusqueda.Text.Trim().ToLower()))
                {
                    ListViewItem item = ListViewLibros.Items.Add(l.GetUbicacion());
                    item.SubItems.Add(l.GetTitulo());
                    item.SubItems.Add(l.GetId().ToString());
                    if (l.GetAlquilado())
                    {
                        item.SubItems.Add("SI");
                        item.BackColor = Color.FromArgb(255, 162, 162);
                    }
                    else
                    {
                        item.SubItems.Add("NO");
                        item.BackColor = Color.FromArgb(180, 255, 140);

                    }
                }

            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            FrmLibroActualizar f = new FrmLibroActualizar(this);
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();
        }

        private void ListViewLibros_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                String alquilado = ListViewLibros.FocusedItem.SubItems[3].Text.ToString();
                if (alquilado.Equals("NO"))
                {
                    ContextMnuBorrar.Enabled = true;
                    ContextMnuModificar.Enabled = true;
                    ContextMnuOpciones.Show(Cursor.Position);
                }
                else
                {
                    ContextMnuBorrar.Enabled = false;
                    ContextMnuModificar.Enabled = false;
                    ContextMnuOpciones.Show(Cursor.Position);
                }

                
            }
        }

        private void ContextMnuModificar_Click(object sender, EventArgs e)
        {
            String id = ListViewLibros.FocusedItem.SubItems[2].Text;
            FrmLibroActualizar f = new FrmLibroActualizar(this,id);
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();

        }

        private void ContextMnuBorrar_Click(object sender, EventArgs e)
        {
            String id = ListViewLibros.FocusedItem.SubItems[2].Text;
            DialogResult result = MessageBox.Show("¿Seguro que desea borrar el libro " + id + "?",
                "Borrar Libro", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                //Borramos de ListaLibros                
                for (int i = 0; i < FrmPadre.ListaLibros.Count; i++)
                {
                    if (FrmPadre.ListaLibros[i].GetId() == Convert.ToInt32(id))
                    {
                        FrmPadre.ListaLibros.RemoveAt(i);
                    }
                }

                //Actualizamos ListView
                TxtBoxBusqueda.Text = "";
                ActualizarLibros();

            }
        }
    }
}
