using System;
using System.Windows.Forms;

namespace MiBiblioteca
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            try
            {
                GestorBiblioteca.CargarTodo();
                ActualizarEstado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los ficheros iniciales: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ActualizarEstado()
        {
            lblEstado.Text = "Usuarios: " + GestorBiblioteca.ListaPersonas.Count +
                             "   |   Libros: " + GestorBiblioteca.ListaLibros.Count +
                             "   |   Movimientos: " + GestorBiblioteca.ListaMovimientos.Count +
                             "   |   Pulsa F1 para ayuda contextual";
        }

        private void AbrirFormularioUnico(Form nuevoForm)
        {
            foreach (Form hijo in this.MdiChildren)
            {
                if (hijo.GetType() == nuevoForm.GetType())
                {
                    hijo.BringToFront();
                    nuevoForm.Dispose();
                    return;
                }
            }

            nuevoForm.MdiParent = this;
            nuevoForm.Show();
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico(new FrmUsuarios(this));
        }

        private void librosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico(new FrmLibros(this));
        }

        private void prestamosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico(new FrmPrestamos(this));
        }

        private void movimientosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico(new FrmMovimientos());
        }

        private void ayudaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Guía rápida de Mi Biblioteca:\n\n" +
                "- Usuarios: Alta, baja, modificación y búsqueda de Alumnos, PAS y Profesores.\n" +
                "- Libros: Gestión de catálogo (Sala / Almacén) y su código único.\n" +
                "- Préstamos / Devoluciones: Realiza préstamos (calcula fecha límite) y devoluciones (calcula sanción si hay retraso).\n" +
                "- Movimientos: Consulta, filtra y modifica el histórico de transacciones.\n\n" +
                "Consejo: Pulsa F1 sobre cualquier campo o botón para ver su ayuda contextual.",
                "Ayuda de la Biblioteca",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                GestorBiblioteca.GuardarAlSalir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los datos en fichero: " + ex.Message, "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
