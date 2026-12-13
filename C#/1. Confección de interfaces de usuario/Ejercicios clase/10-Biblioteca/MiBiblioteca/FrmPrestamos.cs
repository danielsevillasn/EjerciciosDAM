using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiBiblioteca
{
    public partial class FrmPrestamos : Form
    {
        private readonly FrmPrincipal padre;

        public FrmPrestamos(FrmPrincipal frmPadre)
        {
            InitializeComponent();
            padre = frmPadre;
        }

        private void FrmPrestamos_Load(object sender, EventArgs e)
        {
            RecargarCombos();
        }

        private void RecargarCombos()
        {
            cmbUsuarios.Items.Clear();
            foreach (Persona p in GestorBiblioteca.ListaPersonas)
            {
                cmbUsuarios.Items.Add(p);
            }
            if (cmbUsuarios.Items.Count > 0) cmbUsuarios.SelectedIndex = 0;

            cmbLibrosDisponibles.Items.Clear();
            cmbLibrosPrestados.Items.Clear();

            foreach (Libro l in GestorBiblioteca.ListaLibros)
            {
                if (l.Prestado)
                    cmbLibrosPrestados.Items.Add(l);
                else
                    cmbLibrosDisponibles.Items.Add(l);
            }

            if (cmbLibrosDisponibles.Items.Count > 0)
                cmbLibrosDisponibles.SelectedIndex = 0;
            else
                lblInfoPrestamo.Text = "No hay libros disponibles en este momento.";

            if (cmbLibrosPrestados.Items.Count > 0)
                cmbLibrosPrestados.SelectedIndex = 0;
            else
                lblInfoDevolucion.Text = "No hay libros prestados actualmente.";

            ActualizarPreviewPrestamo(null, EventArgs.Empty);
        }

        private void ActualizarPreviewPrestamo(object sender, EventArgs e)
        {
            Persona p = cmbUsuarios.SelectedItem as Persona;
            Libro l = cmbLibrosDisponibles.SelectedItem as Libro;

            if (p == null)
            {
                lblInfoPrestamo.Text = "No hay usuarios registrados.";
                return;
            }

            if (p.EstaSancionado())
            {
                lblInfoPrestamo.ForeColor = Color.Firebrick;
                lblInfoPrestamo.Text = "USUARIO SANCIONADO hasta el " + p.FechaSancion.Value.ToString("dd/MM/yyyy") + ". No puede sacar libros.";
                return;
            }

            lblInfoPrestamo.ForeColor = SystemColors.ControlText;
            if (l != null)
            {
                DateTime fechaDev = p.CalcularFechaDevolucion(l);
                lblInfoPrestamo.Text = "Fecha límite de devolución calculada: " + fechaDev.ToString("dd/MM/yyyy");
            }
        }

        private Movimiento BuscarUltimoPrestamo(int idLibro)
        {
            for (int i = GestorBiblioteca.ListaMovimientos.Count - 1; i >= 0; i--)
            {
                Movimiento m = GestorBiblioteca.ListaMovimientos[i];
                if (m.IdLibro == idLibro && m.Tipo == "prestamo")
                {
                    return m;
                }
            }
            return null;
        }

        private void cmbLibrosPrestados_SelectedIndexChanged(object sender, EventArgs e)
        {
            Libro l = cmbLibrosPrestados.SelectedItem as Libro;
            if (l == null) return;

            Movimiento ultimo = BuscarUltimoPrestamo(l.Id);
            if (ultimo == null)
            {
                lblInfoDevolucion.Text = "Libro: " + l.Titulo + "\nSin registro previo de préstamo.";
                return;
            }

            string limite = ultimo.FechaDevolucion.HasValue ? ultimo.FechaDevolucion.Value.ToString("dd/MM/yyyy") : "-";
            string estadoRetraso = (ultimo.FechaDevolucion.HasValue && DateTime.Today > ultimo.FechaDevolucion.Value.Date)
                ? "CON RETRASO (" + (DateTime.Today - ultimo.FechaDevolucion.Value.Date).Days + " días)"
                : "En plazo";

            lblInfoDevolucion.Text =
                "Usuario: " + ultimo.NombreUsuario + "\n" +
                "Fecha límite: " + limite + "\n" +
                "Estado: " + estadoRetraso;
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            try
            {
                Persona usuario = cmbUsuarios.SelectedItem as Persona;
                Libro libro = cmbLibrosDisponibles.SelectedItem as Libro;

                if (usuario == null || libro == null)
                {
                    MessageBox.Show("Debes seleccionar un usuario y un libro disponible.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (usuario.EstaSancionado())
                {
                    MessageBox.Show("Operación cancelada: El usuario '" + usuario.Nombre + "' está sancionado hasta el " + usuario.FechaSancion.Value.ToString("dd/MM/yyyy") + ".", "Usuario sancionado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (libro.Prestado)
                {
                    MessageBox.Show("El libro ya se encuentra prestado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DateTime fechaDevolucion = usuario.CalcularFechaDevolucion(libro);
                libro.Prestado = true;

                Movimiento nuevo = new Movimiento(
                    DateTime.Today,
                    "prestamo",
                    usuario.Nombre,
                    usuario.Departamento,
                    libro.Id,
                    libro.Titulo,
                    fechaDevolucion,
                    true
                );
                GestorBiblioteca.ListaMovimientos.Add(nuevo);

                MessageBox.Show("Préstamo realizado correctamente.\nFecha de devolución: " + fechaDevolucion.ToString("dd/MM/yyyy"), "Préstamo registrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RecargarCombos();
                padre.ActualizarEstado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al realizar el préstamo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            try
            {
                Libro libro = cmbLibrosPrestados.SelectedItem as Libro;
                if (libro == null)
                {
                    MessageBox.Show("No hay ningún libro prestado seleccionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Movimiento ultimo = BuscarUltimoPrestamo(libro.Id);
                string nombreUsuario = (ultimo != null) ? ultimo.NombreUsuario : "-";
                string deptoUsuario = (ultimo != null) ? ultimo.DepartamentoUsuario : "-";
                string mensajeExtra = "";

                if (ultimo != null && ultimo.FechaDevolucion.HasValue)
                {
                    Persona usuario = GestorBiblioteca.BuscarPersona(ultimo.NombreUsuario);
                    if (usuario != null)
                    {
                        DateTime sancion = usuario.CalcularSancion(ultimo.FechaDevolucion.Value);
                        if (sancion != DateTime.MinValue)
                        {
                            mensajeExtra = "\n\n¡Devolución con retraso! Usuario sancionado hasta el " + sancion.ToString("dd/MM/yyyy") + ".";
                        }
                    }
                }

                libro.Prestado = false;
                Movimiento devolucion = new Movimiento(
                    DateTime.Today,
                    "devolucion",
                    nombreUsuario,
                    deptoUsuario,
                    libro.Id,
                    libro.Titulo,
                    null,
                    true
                );
                GestorBiblioteca.ListaMovimientos.Add(devolucion);

                MessageBox.Show("Devolución registrada correctamente." + mensajeExtra, "Devolución completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RecargarCombos();
                padre.ActualizarEstado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la devolución: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
