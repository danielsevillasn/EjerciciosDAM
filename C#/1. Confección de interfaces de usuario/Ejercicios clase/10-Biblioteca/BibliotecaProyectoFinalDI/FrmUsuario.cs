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
    public partial class FrmUsuario : Form
    {
        public FrmUsuario()
        {
            InitializeComponent();
        }

        private void FrmUsuario_Load(object sender, EventArgs e)
        {
            //Rellenar ListView con todos los usuarios al inicio
            ActualizarUsuarios();
        }

        public void ActualizarUsuarios()
        {
            //Vaciamos ListView usuarios
            ListViewUsuarios.Items.Clear();
            //Recorremos ListaPersonas para actualizar valores
            foreach (Persona p in FrmPadre.ListaPersonas)
            {
                ListViewItem item = ListViewUsuarios.Items.Add(p.GetTipo());
                item.SubItems.Add(p.GetNombre());
                item.SubItems.Add(p.GetDepartamento());
                if (p.GetFechaSancion() == null)
                {
                    item.SubItems.Add("");
                }
                else
                {
                    item.SubItems.Add(p.GetFechaSancion().ToString());
                    item.BackColor = Color.FromArgb(251, 145, 145);
                }

            }
        }

        private void TxtBoxBusqueda_TextChanged(object sender, EventArgs e)
        {
            //Limpiamos el ListView cada vez que se filtra
            ListViewUsuarios.Items.Clear();
            //Filtramos ListView por el texto que hay escrito en el TextBox
            foreach (Persona p in FrmPadre.ListaPersonas)
            {
                ListViewUsuarios.View = View.Details;
                
                //Si el nombre de la persona contiene el texto del TextBox
                if (p.GetNombre().ToLower().Contains(TxtBoxBusqueda.Text.Trim().ToLower()) ||
                    p.GetTipo().ToLower().Contains(TxtBoxBusqueda.Text.Trim().ToLower()) ||
                    p.GetDepartamento().ToLower().Contains(TxtBoxBusqueda.Text.Trim().ToLower()))
                {
                    ListViewItem lvItemAux = new ListViewItem(p.GetTipo());
                    lvItemAux.SubItems.Add(p.GetNombre());
                    lvItemAux.SubItems.Add(p.GetDepartamento());
                    if (p.GetFechaSancion() == null)
                    {
                        lvItemAux.SubItems.Add("");
                    }
                    else
                    {
                        lvItemAux.SubItems.Add(p.GetFechaSancion().ToString());
                        lvItemAux.BackColor = Color.FromArgb(251, 145, 145);
                    }
                    ListViewUsuarios.Items.Add(lvItemAux);
                }

            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            FrmUsuarioActualizar f = new FrmUsuarioActualizar(this );
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();
        }

        private void ContextMnuModificar_Click(object sender, EventArgs e)
        {
            String nombre = ListViewUsuarios.FocusedItem.SubItems[1].Text;
            FrmUsuarioActualizar f = new FrmUsuarioActualizar(this, nombre.Trim());
            f.StartPosition = FormStartPosition.CenterScreen;
            f.ShowDialog();

        }

        private void ListViewUsuarios_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {                
                ContextMnuOpciones.Show(Cursor.Position);
            }
        }

        private void ContextMnuBorrar_Click(object sender, EventArgs e)
        {
            String nombre = ListViewUsuarios.FocusedItem.SubItems[1].Text;
            DialogResult result = MessageBox.Show("¿Seguro que desea borrar a " + nombre + "?",
                "Borrar Usuario", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                //Borramos de ListaPersonas                
                for (int i = 0; i < FrmPadre.ListaPersonas.Count; i++)
                {
                    if (FrmPadre.ListaPersonas[i].GetNombre().Equals(nombre.Trim()))
                    {
                        FrmPadre.ListaPersonas.RemoveAt(i);
                    }
                }

                //Actualizamos ListView
                TxtBoxBusqueda.Text = "";
                ActualizarUsuarios();

            }
            
        }
    }
}
