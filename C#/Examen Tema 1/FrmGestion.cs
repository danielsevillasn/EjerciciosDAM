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
    public partial class FrmGestion : Form
    {

        List<Proyecto> listaProyectos = new List<Proyecto>();

        public static String nombreTemp = "";
        TreeNode raiz;

        public FrmGestion()
        {
            InitializeComponent();
        }

        private void FrmGestion_Load(object sender, EventArgs e)
        {

            listaProyectos.Clear();
            // Crear el nodo raiz Proyectos (siempre igual)
            raiz = new TreeNode("Proyectos");
            trvProyectos.Nodes.Add(raiz);


        }

        private void btnNuevoProyecto_Click(object sender, EventArgs e)
        {

            // Abrir formulario de alta proyecto para pedir el nombre
            FrmAltaProyecto frm = new FrmAltaProyecto();

            if (frm.ShowDialog(this) == DialogResult.Cancel)
            {
                return;
            }

            // Guardar el nombre del proyecto
            nombreTemp = frm.nombre;

            // Crear lista de tareas para ese proyecto
            List<Tarea> listaTareas = new List<Tarea>();

            // Crear objeto clase proyecto
            Proyecto p = new Proyecto(listaTareas, nombreTemp);

            // Añadir el proyecto a la lista de proyectos
            listaProyectos.Add(p);


            // Crear nodo proyecto con el nombre y añadirlo como hijo del nodo raiz.
            TreeNode proyecto = new TreeNode(nombreTemp);
            proyecto.ImageIndex = 0;
            proyecto.Tag = p;

            raiz.Nodes.Add(proyecto);




        }
        private void btnNuevaTarea_Click(object sender, EventArgs e)
        {

            // Salir si no ha seleccionado un nodo proyecto (no raiz)
            if (trvProyectos.SelectedNode == null || trvProyectos.SelectedNode == raiz)
            {
                MessageBox.Show("Antes selecciona un proyecto");
                return;
            }

            TreeNode proyectoSeleccionado = trvProyectos.SelectedNode;

            // Abrir formulario para pedir los datos de la nueva tarea
            FrmAltaTarea frm = new FrmAltaTarea("", "", "", "", false);

            if (frm.ShowDialog(this) == DialogResult.Cancel)
            {
                return;
            }

            // Guardar los datos
            String tarea = frm.tarea;
            String estado = frm.estado;
            String asignado = frm.asignado;
            String fechalimite = frm.fecha;


            // Crear objeto tarea
            Tarea t = new Tarea(tarea, asignado, fechalimite, estado);

            // Recuperar el objeto proyecto
            Proyecto p = proyectoSeleccionado.Tag as Proyecto;

            // Recuperar lista de tareas
            List<Tarea> listaTareas = p.ListaTareas;

            // Agregar la tarea
            listaTareas.Add(t);

            // Actualizar lista
            ActualizarLvTareas(listaTareas, p.Nombre);

        }


        private void ActualizarLvTareas(List<Tarea> listaTareas, String nombre)
        {
            // Limpiar el listview y establecer el titulo del groupbox con el nombre del proyecto
            lvTareas.Items.Clear();
            gbTareas.Text = "Tareas del Proyecto " + nombre;

            foreach (Tarea t in listaTareas)
            {
                // Recuperar datos
                String tarea = t.TareaN;
                String estado = t.Estado;
                String asignado = t.Asignado;
                String fechalimite = t.Fechalimite;

                // Crear el item con los datos en las columnas
                ListViewItem item = new ListViewItem(tarea);
                item.SubItems.Add(asignado);
                item.SubItems.Add(fechalimite);
                item.SubItems.Add(estado);
                item.Tag = t;

                // Añadir la fila al listview
                lvTareas.Items.Add(item);
            }
        }

        private void trvProyectos_AfterSelect(object sender, TreeViewEventArgs e)
        {

            // Salir si no ha seleccionado un nodo proyecto (no raiz)
            if (trvProyectos.SelectedNode == null || trvProyectos.SelectedNode == raiz)
            {
                return;
            }

            TreeNode proyectoSeleccionado = trvProyectos.SelectedNode;


            // Recuperar el objeto proyecto
            Proyecto p = proyectoSeleccionado.Tag as Proyecto;

            // Recuperar lista de tareas
            List<Tarea> listaTareas = p.ListaTareas;

            // Actualizar el listview cargando las tareas de este proyecto seleccionado
            ActualizarLvTareas(listaTareas, p.Nombre);



        }


        private void btnModificarTarea_Click(object sender, EventArgs e)
        {
            // Salir si no ha seleccionado una tarea del listview
            if (lvTareas.SelectedItems.Count <= 0)
            {
                MessageBox.Show("Selecciona antes la tarea que quieres modificar");
                return;
            }


            // Salir si no ha seleccionado un nodo proyecto (no raiz)
            if (trvProyectos.SelectedNode == null || trvProyectos.SelectedNode == raiz)
            {
                MessageBox.Show("Antes selecciona un proyecto");
                return;
            }


            TreeNode proyectoSeleccionado = trvProyectos.SelectedNode;


            Tarea t = lvTareas.SelectedItems[0].Tag as Tarea;

            // Abrir formulario (rellenando datos de la tarea ya existente
            FrmAltaTarea frm = new FrmAltaTarea(t.TareaN, t.Estado, t.Asignado, t.Fechalimite, true);

            if (frm.ShowDialog(this) == DialogResult.Cancel)
            {
                MessageBox.Show("Cancelado. No se ha actualizado la tarea.");
                return;
            }


            // Si se ha pulsado aceptar, guardar datos de la tarea y reemplazarlos.

            // Guardar los datos
            String tarea = frm.tarea;
            String estado = frm.estado;
            String asignado = frm.asignado;
            String fechalimite = frm.fecha;


            // Crear objeto tarea
            Tarea tActualizado = new Tarea(tarea, asignado, fechalimite, estado);

            // Recuperar el objeto proyecto
            Proyecto p = proyectoSeleccionado.Tag as Proyecto;


            // Recuperar lista de tareas
            List<Tarea> listaTareas = p.ListaTareas;

            listaTareas.Remove(t);

            // Agregar la tarea
            listaTareas.Add(tActualizado);

            ActualizarLvTareas(listaTareas, p.Nombre);

        }

        private void btnGuardarFichero_Click(object sender, EventArgs e)
        {


            // Salir si no ha seleccionado un nodo proyecto (no raiz)
            if (trvProyectos.SelectedNode == null || trvProyectos.SelectedNode == raiz)
            {
                MessageBox.Show("Selecciona un proyecto que quieras guardar en archivo");
                return;
            }

            String rutaArchivo = "";


            // Dialogo donde pedimos el nombre del archivo (txt)
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Texto|*.txt";
                dlg.FileName = "datosProyecto.txt";
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    // Guardar la ruta completa
                    rutaArchivo = dlg.FileName;
                }
                else
                {
                    // Salir si se cancela el dialogo
                    return;
                }
            }


            TreeNode proyectoSeleccionado = trvProyectos.SelectedNode;
            Proyecto p = proyectoSeleccionado.Tag as Proyecto;

            String nombreProyecto = p.Nombre;


            // Recuperar lista de tareas
            List<Tarea> listaTareas = p.ListaTareas;

            String tareaCompleta;

            List<String> tareasCompletas = new List<String>();

            // Escribir todos los datos de una tarea en una linea y añadirlo a una lista
            foreach (Tarea t in listaTareas)
            {
                tareaCompleta = "";

                tareaCompleta += "Tarea: " + t.TareaN + " | ";
                tareaCompleta += "Asignado: " + t.Asignado + " | ";
                tareaCompleta += "Fecha Limite: " + t.Fechalimite + " | ";
                tareaCompleta += "Estado: " + t.Estado + " | ";

                tareasCompletas.Add(tareaCompleta);
            }

            // Abrir archivo y guardar todo
            try
            {
 
                // Escribir encabezado
                File.WriteAllText(rutaArchivo, nombreProyecto + "\nTareas:\n\n");

                // Añadir las tareas en cada linea y con separador.
                foreach (String tarea in tareasCompletas)
                {
                    File.AppendAllText(rutaArchivo, tarea + "\n-------------------------------------------\n");
                }

            }
            catch (Exception ex)
            {
                // Mensaje de error
                MessageBox.Show("No se ha podido guardar. Error: " + ex.Message);
            }


            MessageBox.Show("Archivo guardado correctamente.");

        }

    }
}
