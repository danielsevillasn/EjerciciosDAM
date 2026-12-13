using System;
using System.Windows.Forms;

namespace MiBiblioteca
{
    public partial class FrmMovimientos : Form
    {
        public FrmMovimientos()
        {
            InitializeComponent();
        }

        private void FrmMovimientos_Load(object sender, EventArgs e)
        {
            cmbFiltroTipo.SelectedIndex = 0;
            cmbEditTipo.SelectedIndex = 0;
            CargarLista();
        }

        private void CargarLista()
        {
            lsvMovimientos.Items.Clear();

            string fTitulo = txtFiltroTitulo.Text.Trim().ToLower();
            string fUsuario = txtFiltroUsuario.Text.Trim().ToLower();
            string fDepto = txtFiltroDepto.Text.Trim().ToLower();
            string fTipo = cmbFiltroTipo.SelectedItem != null ? cmbFiltroTipo.SelectedItem.ToString() : "Todos";

            foreach (Movimiento m in GestorBiblioteca.ListaMovimientos)
            {
                if (fTitulo != "" && !m.TituloLibro.ToLower().Contains(fTitulo)) continue;
                if (fUsuario != "" && !m.NombreUsuario.ToLower().Contains(fUsuario)) continue;
                if (fDepto != "" && !m.DepartamentoUsuario.ToLower().Contains(fDepto)) continue;
                if (fTipo != "Todos" && !m.Tipo.Equals(fTipo, StringComparison.OrdinalIgnoreCase)) continue;
                if (chkFiltrarFecha.Checked && m.FechaMovimiento.Date != dtpFiltroFecha.Value.Date) continue;

                ListViewItem item = new ListViewItem(m.FechaMovimiento.ToString("dd/MM/yyyy"));
                item.SubItems.Add(m.Tipo);
                item.SubItems.Add(m.NombreUsuario);
                item.SubItems.Add(m.DepartamentoUsuario);
                item.SubItems.Add(m.TituloLibro);
                item.SubItems.Add(m.IdLibro.ToString());
                item.SubItems.Add(m.FechaDevolucion.HasValue ? m.FechaDevolucion.Value.ToString("dd/MM/yyyy") : "-");
                item.Tag = m;
                lsvMovimientos.Items.Add(item);
            }
        }

        private void lsvMovimientos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvMovimientos.SelectedItems.Count == 0) return;

            Movimiento m = (Movimiento)lsvMovimientos.SelectedItems[0].Tag;
            cmbEditTipo.SelectedItem = m.Tipo;
            txtEditUsuario.Text = m.NombreUsuario;
            txtEditDepto.Text = m.DepartamentoUsuario;
            dtpEditFecha.Value = m.FechaMovimiento;
            chkEditLimite.Checked = m.FechaDevolucion.HasValue;
            if (m.FechaDevolucion.HasValue)
            {
                dtpEditLimite.Value = m.FechaDevolucion.Value;
            }
        }

        private void btnGuardarCambio_Click(object sender, EventArgs e)
        {
            if (lsvMovimientos.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecciona un movimiento de la lista para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEditUsuario.Text))
            {
                MessageBox.Show("El nombre de usuario no puede estar vacío.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Movimiento m = (Movimiento)lsvMovimientos.SelectedItems[0].Tag;
            m.Tipo = cmbEditTipo.SelectedItem.ToString();
            m.NombreUsuario = txtEditUsuario.Text.Trim();
            m.DepartamentoUsuario = string.IsNullOrWhiteSpace(txtEditDepto.Text) ? "-" : txtEditDepto.Text.Trim();
            m.FechaMovimiento = dtpEditFecha.Value.Date;
            m.FechaDevolucion = chkEditLimite.Checked ? (DateTime?)dtpEditLimite.Value.Date : null;

            CargarLista();
            MessageBox.Show("Movimiento actualizado.", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarLista();
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtFiltroTitulo.Text = "";
            txtFiltroUsuario.Text = "";
            txtFiltroDepto.Text = "";
            cmbFiltroTipo.SelectedIndex = 0;
            chkFiltrarFecha.Checked = false;
            CargarLista();
        }

        private void chkFiltrarFecha_CheckedChanged(object sender, EventArgs e)
        {
            dtpFiltroFecha.Enabled = chkFiltrarFecha.Checked;
        }

        private void chkEditLimite_CheckedChanged(object sender, EventArgs e)
        {
            dtpEditLimite.Enabled = chkEditLimite.Checked;
        }
    }
}
