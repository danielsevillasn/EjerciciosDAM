namespace ExamenAylenBien
{
    partial class FrmGestion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGestion));
            trvProyectos = new TreeView();
            imageList1 = new ImageList(components);
            lvTareas = new ListView();
            Tarea = new ColumnHeader();
            AsignadoA = new ColumnHeader();
            FechaLimite = new ColumnHeader();
            Estado = new ColumnHeader();
            btnNuevoProyecto = new Button();
            btnNuevaTarea = new Button();
            btnModificarTarea = new Button();
            btnGuardarFichero = new Button();
            gbTareas = new GroupBox();
            gbTareas.SuspendLayout();
            SuspendLayout();
            // 
            // trvProyectos
            // 
            trvProyectos.ImageIndex = 0;
            trvProyectos.ImageList = imageList1;
            trvProyectos.Location = new Point(28, 64);
            trvProyectos.Name = "trvProyectos";
            trvProyectos.SelectedImageIndex = 0;
            trvProyectos.Size = new Size(327, 514);
            trvProyectos.TabIndex = 0;
            trvProyectos.AfterSelect += trvProyectos_AfterSelect;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "folder.png");
            // 
            // lvTareas
            // 
            lvTareas.Columns.AddRange(new ColumnHeader[] { Tarea, AsignadoA, FechaLimite, Estado });
            lvTareas.GridLines = true;
            lvTareas.Location = new Point(31, 30);
            lvTareas.Name = "lvTareas";
            lvTareas.Size = new Size(674, 514);
            lvTareas.SmallImageList = imageList1;
            lvTareas.TabIndex = 1;
            lvTareas.UseCompatibleStateImageBehavior = false;
            lvTareas.View = View.Details;
            // 
            // Tarea
            // 
            Tarea.Text = "Tarea";
            Tarea.Width = 200;
            // 
            // AsignadoA
            // 
            AsignadoA.Text = "Asignado a";
            AsignadoA.Width = 120;
            // 
            // FechaLimite
            // 
            FechaLimite.Text = "Fecha Límite";
            FechaLimite.Width = 120;
            // 
            // Estado
            // 
            Estado.Text = "Estado";
            Estado.Width = 120;
            // 
            // btnNuevoProyecto
            // 
            btnNuevoProyecto.Location = new Point(443, 606);
            btnNuevoProyecto.Name = "btnNuevoProyecto";
            btnNuevoProyecto.Size = new Size(164, 34);
            btnNuevoProyecto.TabIndex = 2;
            btnNuevoProyecto.Text = "Nuevo Proyecto";
            btnNuevoProyecto.UseVisualStyleBackColor = true;
            btnNuevoProyecto.Click += btnNuevoProyecto_Click;
            // 
            // btnNuevaTarea
            // 
            btnNuevaTarea.Location = new Point(613, 606);
            btnNuevaTarea.Name = "btnNuevaTarea";
            btnNuevaTarea.Size = new Size(164, 34);
            btnNuevaTarea.TabIndex = 2;
            btnNuevaTarea.Text = "Nueva tarea";
            btnNuevaTarea.UseVisualStyleBackColor = true;
            btnNuevaTarea.Click += btnNuevaTarea_Click;
            // 
            // btnModificarTarea
            // 
            btnModificarTarea.Location = new Point(783, 606);
            btnModificarTarea.Name = "btnModificarTarea";
            btnModificarTarea.Size = new Size(164, 34);
            btnModificarTarea.TabIndex = 2;
            btnModificarTarea.Text = "Modificar tarea";
            btnModificarTarea.UseVisualStyleBackColor = true;
            btnModificarTarea.Click += btnModificarTarea_Click;
            // 
            // btnGuardarFichero
            // 
            btnGuardarFichero.Location = new Point(953, 606);
            btnGuardarFichero.Name = "btnGuardarFichero";
            btnGuardarFichero.Size = new Size(164, 34);
            btnGuardarFichero.TabIndex = 2;
            btnGuardarFichero.Text = "Guardar fichero";
            btnGuardarFichero.UseVisualStyleBackColor = true;
            btnGuardarFichero.Click += btnGuardarFichero_Click;
            // 
            // gbTareas
            // 
            gbTareas.Controls.Add(lvTareas);
            gbTareas.Location = new Point(391, 64);
            gbTareas.Name = "gbTareas";
            gbTareas.Size = new Size(726, 514);
            gbTareas.TabIndex = 3;
            gbTareas.TabStop = false;
            // 
            // FrmGestion
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1138, 673);
            Controls.Add(gbTareas);
            Controls.Add(btnGuardarFichero);
            Controls.Add(btnModificarTarea);
            Controls.Add(btnNuevaTarea);
            Controls.Add(btnNuevoProyecto);
            Controls.Add(trvProyectos);
            Name = "FrmGestion";
            Text = "Gestion de Proyectos";
            Load += FrmGestion_Load;
            gbTareas.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TreeView trvProyectos;
        private ListView lvTareas;
        private ColumnHeader Tarea;
        private ColumnHeader AsignadoA;
        private ColumnHeader FechaLimite;
        private ColumnHeader Estado;
        private Button btnNuevoProyecto;
        private Button btnNuevaTarea;
        private Button btnModificarTarea;
        private Button btnGuardarFichero;
        private ImageList imageList1;
        private GroupBox gbTareas;
    }
}