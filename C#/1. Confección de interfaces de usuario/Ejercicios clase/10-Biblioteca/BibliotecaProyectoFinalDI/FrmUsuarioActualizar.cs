using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaProyectoFinalDI
{
    public partial class FrmUsuarioActualizar : Form
    {
        internal FrmUsuario f;
        internal String NombrePersona;
        private Persona Pers;

        public FrmUsuarioActualizar()
        {
            InitializeComponent();
        }

        public FrmUsuarioActualizar(FrmUsuario f)
        {
            InitializeComponent();
            this.f = f;
   
        }

        public FrmUsuarioActualizar(FrmUsuario f , String nombrePersona)
        {
            InitializeComponent();
            this.f = f;
            this.NombrePersona = nombrePersona;

        }

        private void FrmUsuarioActualizar_Load(object sender, EventArgs e)
        {
            //Dependiendo de si queremos añadir o modificar
            if (NombrePersona != null) //Entra al if cuando modificamos una persona
            {                
                foreach (Persona p in  FrmPadre.ListaPersonas)
                {
                    if (p.GetNombre().Trim().Equals(NombrePersona.Trim()))
                    {
                        this.Pers = p;
                    }
                }
                //Deshabilitamos todos los RadioButtons
                switch (Pers.GetTipo().ToLower())
                {
                    case "alumno":
                        RbtnAlumno.Checked = true;
                        break;
                    case "profesor":
                        RbtnProfesor.Checked = true;
                        break;
                    case "pas":
                        RbtnPas.Checked = true;
                        break;
                }
                RbtnAlumno.Enabled = false;
                RbtnProfesor.Enabled = false;
                RbtnPas.Enabled = false;

                //Colocamos los valores de pers en los TextBox
                TxtBoxDepartamento.Text = Pers.GetDepartamento();
                TxtBoxNombre.Text = Pers.GetNombre();

                //Cambiamos el texto al boton de agregar
                BtnConfirmar.Text = "Guardar";
            }
           
        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {

            if (TxtBoxNombre.Text.Trim().Equals("") || TxtBoxDepartamento.Text.Trim().Equals("") ||
               ( !RbtnAlumno.Checked && !RbtnPas.Checked && !RbtnProfesor.Checked))
            {
                MessageBox.Show("No puede dejar campos vacíos.","Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            else
            {
                //Dependiendo de si queremos modificar o añadir usuarios
                if (NombrePersona != null) //Modificar usuario
                {
                    //Recorremos la lista de personas para comprobar que no existe el nombre
                    bool encontrado = false;
                    foreach (Persona p in FrmPadre.ListaPersonas)
                    {
                        if (p.GetNombre().Equals(TxtBoxNombre.Text.Trim()))
                        {
                            encontrado = true;
                            MessageBox.Show("No se ha podido modificar el usuario porque ya existía el nombre.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    if (!encontrado)
                    {
                        //Le damos valores a Pers con los TextBox
                        Pers.SetNombre(TxtBoxNombre.Text.Trim());
                        Pers.SetDepartamento(TxtBoxDepartamento.Text.Trim());
                        //Actualizamos el ListView con los nuevos valores
                        f.ActualizarUsuarios();
                    }
                    this.Close();
                }
                else //Añadir usuario
                {
                    int tamanioListaPrevio = FrmPadre.ListaPersonas.Count;
                    Persona p = null;
                    if (RbtnAlumno.Checked)
                    {
                        p = new Alumno(TxtBoxNombre.Text.Trim(), TxtBoxDepartamento.Text.Trim());
                    }
                    else if (RbtnProfesor.Checked)
                    {
                        p = new Profesor(TxtBoxNombre.Text.Trim(), TxtBoxDepartamento.Text.Trim());
                    }
                    else
                    {
                        p = new Pas(TxtBoxNombre.Text.Trim(), TxtBoxDepartamento.Text.Trim());
                    }
                    //Añadimos a la ListaPersonas                
                    //Comparamos tamaños de la lista para saber si se ha añadido correctamente
                    if (tamanioListaPrevio == FrmPadre.ListaPersonas.Count)
                    {
                        MessageBox.Show("No se ha podido añadir el usuario porque ya existía el nombre.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    //Actualizamos el ListView
                    f.ActualizarUsuarios();
                    //Cerramos el formulario
                    this.Close();
                }

            }

            
        }
    }
}
