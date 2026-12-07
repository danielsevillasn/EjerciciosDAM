namespace ExamenAylenBien
{
    public partial class FrmPadre : Form
    {
        FrmGestion frm;
        public FrmPadre()
        {
            InitializeComponent();
        }

        private void FrmPadre_Load(object sender, EventArgs e)
        {

        }

        private void tspGestor_Click(object sender, EventArgs e)
        {

            // Crear un nuevo formulario y abrirlo como mdi hijo
            FrmGestion frm = new FrmGestion();
            frm.MdiParent = this;

            frm.Show();
        }

        private void tspSalir_Click(object sender, EventArgs e)
        {
            // Abrir messagebox con botones de si y no
            if (MessageBox.Show("¿Salir de la aplicación?", "Salir",
             MessageBoxButtons.YesNo, MessageBoxIcon.Question)
             == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                return;
            }
        }

        private void tspmCascada_Click(object sender, EventArgs e)
        {

            this.LayoutMdi(MdiLayout.Cascade);

            // MdiLayout.Cascade;
        }

        private void tspmMosaicoVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
            // MdiLayout.TileVertical;
        }

        private void tspmMosaicoHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
            // MdiLayout.TileHorizontal;
        }
    }
}
