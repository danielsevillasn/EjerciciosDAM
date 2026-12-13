using System;
using System.Windows.Forms;

namespace MiBiblioteca
{
    public partial class FrmLibros : Form
    {
        private readonly FrmPrincipal padre;

        public FrmLibros(FrmPrincipal frmPadre)
        {
            InitializeComponent();
            padre = frmPadre;
        }

        private void FrmLibros_Load(object sender, EventArgs e)
        {
            cmbUbicacion.SelectedIndex = 0;
            CargarLista("");
        }

        private void CargarLista(string filtroTitulo)
        {
            lsvLibros.Items.Clear();
            string filtro = filtroTitulo.Trim().ToLower();

            foreach (Libro l in GestorBiblioteca.ListaLibros)
            {
                if (filtro != "" && !l.Titulo.ToLower().Contains(filtro))
                {
                    continue;
                }

                ListViewItem item = new ListViewItem(l.Id.ToString());
                item.SubItems.Add(l.Titulo);
                item.SubItems.Add(l.Ubicacion);
                item.SubItems.Add(l.Prestado ? "Prestado" : "Disponible");
                item.Tag = l;
                lsvLibros.Items.Add(item);
            }
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            try
            {
                int id;
                if (!int.TryParse(txtId.Text.Trim(), out id) || id <= 0)
                {
                    MessageBox.Show("El código identificador debe ser un número entero positivo.", "Código inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string titulo = txtTitulo.Text.Trim();
                if (string.IsNullOrEmpty(titulo))
                {
                    MessageBox.Show("Debes introducir el título del libro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (GestorBiblioteca.BuscarLibro(id) != null)
                {
                    MessageBox.Show("Error: Ya existe un libro con el código " + id + ".", "Código duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string ubicacion = cmbUbicacion.SelectedItem.ToString();
                GestorBiblioteca.ListaLibros.Add(new Libro(ubicacion, titulo, id));

                CargarLista("");
                LimpiarCampos();
                padre.ActualizarEstado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al dar de alta el libro: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (lsvLibros.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Selecciona un libro de la lista para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Libro seleccionado = (Libro)lsvLibros.SelectedItems[0].Tag;

                int nuevoId;
                if (!int.TryParse(txtId.Text.Trim(), out nuevoId) || nuevoId <= 0)
                {
                    MessageBox.Show("El código identificador debe ser un número entero positivo.", "Código inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string nuevoTitulo = txtTitulo.Text.Trim();
                if (string.IsNullOrEmpty(nuevoTitulo))
                {
                    MessageBox.Show("El título no puede estar vacío.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Libro existente = GestorBiblioteca.BuscarLibro(nuevoId);
                if (existente != null && existente != seleccionado)
                {
                    MessageBox.Show("Error: Ya existe otro libro con el código " + nuevoId + ".", "Código duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                seleccionado.Id = nuevoId;
                seleccionado.Titulo = nuevoTitulo;
                seleccionado.Ubicacion = cmbUbicacion.SelectedItem.ToString();

                CargarLista("");
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar el libro: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (lsvLibros.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecciona un libro de la lista para borrar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Libro seleccionado = (Libro)lsvLibros.SelectedItems[0].Tag;
            if (seleccionado.Prestado)
            {
                MessageBox.Show("No se puede borrar un libro que está prestado actualmente.", "Operación cancelada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Seguro que deseas borrar '" + seleccionado.Titulo + "'?", "Confirmar borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                GestorBiblioteca.ListaLibros.Remove(seleccionado);
                CargarLista("");
                LimpiarCampos();
                padre.ActualizarEstado();
            }
        }

        private void lsvLibros_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvLibros.SelectedItems.Count == 0) return;

            Libro l = (Libro)lsvLibros.SelectedItems[0].Tag;
            txtId.Text = l.Id.ToString();
            txtTitulo.Text = l.Titulo;
            cmbUbicacion.SelectedItem = l.Ubicacion;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarLista(txtBuscar.Text);
        }

        private void btnVerTodos_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            CargarLista("");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtId.Text = "";
            txtTitulo.Text = "";
            cmbUbicacion.SelectedIndex = 0;
            lsvLibros.SelectedItems.Clear();
        }
    }
}
