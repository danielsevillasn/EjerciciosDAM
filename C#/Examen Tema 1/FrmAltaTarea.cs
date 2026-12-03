using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamenAylenBien
{
    public partial class FrmAltaTarea : Form
    {
        public String tarea = "";
        public String estado = "";
        public String asignado = "";
        public String fecha = "";
        bool modificar = false;

        public FrmAltaTarea(String tarea, String estado, String asignado, String fecha, bool modificar)
        {
            this.modificar = modificar;
            this.tarea = tarea;
            this.estado = estado;
            this.asignado = asignado;
            this.fecha = fecha;

            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {

            // Regresar si faltan datos por rellenar.
            if (rtxTarea.Text.Trim() == "" || rtxEstado.Text.Trim() == "" || rtxAsignado.Text.Trim() == "" || rtxFecha.Text.Trim() == null)
            {
                MessageBox.Show("Faltan datos por rellenar.");
                return;
            }

            // Guardar los valores
            tarea = rtxTarea.Text;
            estado = rtxEstado.Text;
            asignado = rtxAsignado.Text;
            fecha = rtxFecha.Text;

            // Salir de la ventana con ok
            this.DialogResult = DialogResult.OK;


        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Salir a la ventana con cancel
            this.DialogResult = DialogResult.Cancel;
        }

        private void FrmAltaTarea_Load(object sender, EventArgs e)
        {
            // Cargar los datos (en caso de que se quiera modificar tarea tendran contenido, sino estarán en blanco).
            rtxTarea.Text = tarea;
            rtxFecha.Text = fecha;
            rtxAsignado.Text = asignado;
            rtxEstado.Text = estado;

            if (modificar)
            {
                this.Text = "Modificar la tarea: " + rtxTarea.Text;
                lblMain.Text = "Cambia los datos que quieras";
            } else
            {
                this.Text = "Crear nueva tarea";
            }

        }
    }
}
