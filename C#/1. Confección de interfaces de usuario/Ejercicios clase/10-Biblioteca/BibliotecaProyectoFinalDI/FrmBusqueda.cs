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
    public partial class FrmBusqueda : Form
    {
        public FrmBusqueda()
        {
            InitializeComponent();
        }

        private void FrmBusqueda_Load(object sender, EventArgs e)
        {
            actualizarValoresBusqueda();
        }

        private void actualizarValoresBusqueda()
        {
            LvMovimientos.Items.Clear();
            foreach (Movimiento m in FrmPadre.ListaMovimientos)
            {
                if (m.GetTipo().Equals("prestamo"))
                {
                    ListViewItem item = LvMovimientos.Items.Add(m.GetLibro().GetId().ToString());
                    item.SubItems.Add(m.GetUsuario().GetNombre());
                    item.SubItems.Add(m.GetLibro().GetTitulo());
                    item.SubItems.Add(m.GetFechaDevolucion().ToString());

                }

            }
        }

        private void ContextMnuFecha_Click(object sender, EventArgs e)
        {
            String respuesta = Microsoft.VisualBasic.Interaction.InputBox("Indique cuantos dias desea añadir : ", "Modificando fecha entrega", "");
            try
            {
                String fechaAnterior = LvMovimientos.FocusedItem.SubItems[3].Text;
                String nombrePersona = LvMovimientos.FocusedItem.SubItems[1].Text;
                String idLibro = LvMovimientos.FocusedItem.Text;
                String fechaNueva = "";


                string id = LvMovimientos.FocusedItem.Text.ToString();
                int diasAnnadir = Convert.ToInt32(respuesta);
                bool cambiado = false;
                int i = 0;
                do
                {
                    Movimiento m = FrmPadre.ListaMovimientos[i];
                    if (m.GetTipo().Equals("prestamo"))
                    {
                        if (m.GetLibro().GetId() == Convert.ToInt32(id))
                        {
                            m.GetFechaDevolucion().AddDays(diasAnnadir);
                            fechaNueva = m.GetFechaDevolucion().ToString();
                            MessageBox.Show("Fecha actualizada : " + m.GetFechaDevolucion().ToString(), "Nueva fecha", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            cambiado = true;
                        }
                        actualizarValoresBusqueda();
                    }
                    i++;

                } while (!cambiado);

            }
            catch (FormatException ex)
            {
                MessageBox.Show("Debe introducir un numero", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void LvMovimientos_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ContextMnuOpciones.Enabled = true;
                ContextMnuFecha.Enabled = true;
                ContextMnuOpciones.Show(Cursor.Position);
            }
        }
    }
}
