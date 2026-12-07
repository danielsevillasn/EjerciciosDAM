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
    public partial class FrmAltaProyecto : Form
    {

        public String nombre = "";

        public FrmAltaProyecto()
        {
            InitializeComponent();
        }

        private void FrmAltaProyecto_Load(object sender, EventArgs e)
        {



        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (rtxNombre.Text.Trim() == "")
            {
                MessageBox.Show("El nombre está vacío");
                return;
            }

            nombre = rtxNombre.Text;
            this.DialogResult = DialogResult.OK;



        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult= DialogResult.Cancel;
        }
    }
}
