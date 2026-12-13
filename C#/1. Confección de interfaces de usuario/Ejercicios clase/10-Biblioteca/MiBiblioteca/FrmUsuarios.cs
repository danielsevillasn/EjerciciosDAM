using System;
using System.Windows.Forms;

namespace MiBiblioteca
{
    public partial class FrmUsuarios : Form
    {
        private readonly FrmPrincipal padre;

        public FrmUsuarios(FrmPrincipal frmPadre)
        {
            InitializeComponent();
            padre = frmPadre;
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            cmbTipo.SelectedIndex = 0;
            CargarLista("");
        }

        private void CargarLista(string filtroNombre)
        {
            lsvUsuarios.Items.Clear();
            string filtro = filtroNombre.Trim().ToLower();

            foreach (Persona p in GestorBiblioteca.ListaPersonas)
            {
                if (filtro != "" && !p.Nombre.ToLower().Contains(filtro))
                {
                    continue;
                }

                ListViewItem item = new ListViewItem(p.Nombre);
                item.SubItems.Add(p.Tipo);
                item.SubItems.Add(p.Departamento);
                item.SubItems.Add(p.FechaSancion.HasValue ? p.FechaSancion.Value.ToString("dd/MM/yyyy") : "-");
                item.Tag = p;
                lsvUsuarios.Items.Add(item);
            }
        }

        private Persona CrearPersonaSegunTipo(string tipo, string nombre, string depto, DateTime? sancion)
        {
            if (tipo == "Profesor") return new Profesor(nombre, depto, sancion);
            if (tipo == "Pas") return new Pas(nombre, depto, sancion);
            return new Alumno(nombre, depto, sancion);
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                string depto = txtDepartamento.Text.Trim();
                string tipo = cmbTipo.SelectedItem.ToString();

                if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(depto))
                {
                    MessageBox.Show("Debes introducir el nombre y el departamento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (GestorBiblioteca.BuscarPersona(nombre) != null)
                {
                    MessageBox.Show("Error: Ya existe un usuario registrado con el nombre '" + nombre + "'.", "Usuario duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DateTime? sancion = chkSancion.Checked ? (DateTime?)dtpSancion.Value.Date : null;
                Persona nueva = CrearPersonaSegunTipo(tipo, nombre, depto, sancion);
                GestorBiblioteca.ListaPersonas.Add(nueva);

                CargarLista("");
                LimpiarCampos();
                padre.ActualizarEstado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al dar de alta al usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (lsvUsuarios.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Selecciona un usuario de la lista para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Persona seleccionada = (Persona)lsvUsuarios.SelectedItems[0].Tag;
                string nuevoNombre = txtNombre.Text.Trim();
                string nuevoDepto = txtDepartamento.Text.Trim();
                string nuevoTipo = cmbTipo.SelectedItem.ToString();

                if (string.IsNullOrEmpty(nuevoNombre) || string.IsNullOrEmpty(nuevoDepto))
                {
                    MessageBox.Show("El nombre y el departamento no pueden estar vacíos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Persona existente = GestorBiblioteca.BuscarPersona(nuevoNombre);
                if (existente != null && existente != seleccionada)
                {
                    MessageBox.Show("Error: Ya existe otro usuario con el nombre '" + nuevoNombre + "'.", "Nombre duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DateTime? sancion = chkSancion.Checked ? (DateTime?)dtpSancion.Value.Date : null;
                int indice = GestorBiblioteca.ListaPersonas.IndexOf(seleccionada);
                if (indice >= 0)
                {
                    GestorBiblioteca.ListaPersonas[indice] = CrearPersonaSegunTipo(nuevoTipo, nuevoNombre, nuevoDepto, sancion);
                }

                CargarLista("");
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar el usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (lsvUsuarios.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecciona un usuario de la lista para borrar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Persona seleccionada = (Persona)lsvUsuarios.SelectedItems[0].Tag;
            if (MessageBox.Show("¿Seguro que deseas borrar a '" + seleccionada.Nombre + "'?", "Confirmar borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                GestorBiblioteca.ListaPersonas.Remove(seleccionada);
                CargarLista("");
                LimpiarCampos();
                padre.ActualizarEstado();
            }
        }

        private void lsvUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvUsuarios.SelectedItems.Count == 0) return;

            Persona p = (Persona)lsvUsuarios.SelectedItems[0].Tag;
            cmbTipo.SelectedItem = p.Tipo;
            txtNombre.Text = p.Nombre;
            txtDepartamento.Text = p.Departamento;
            chkSancion.Checked = p.FechaSancion.HasValue;
            if (p.FechaSancion.HasValue)
            {
                dtpSancion.Value = p.FechaSancion.Value;
            }
        }

        private void chkSancion_CheckedChanged(object sender, EventArgs e)
        {
            dtpSancion.Enabled = chkSancion.Checked;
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
            cmbTipo.SelectedIndex = 0;
            txtNombre.Text = "";
            txtDepartamento.Text = "";
            chkSancion.Checked = false;
            lsvUsuarios.SelectedItems.Clear();
        }
    }
}
