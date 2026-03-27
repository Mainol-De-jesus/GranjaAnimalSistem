using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FormGestionPersonal : Form
    {
        public int UsuarioActualID { get; set; }

        public FormGestionPersonal(int usuarioID)
        {
            UsuarioActualID = usuarioID;
            InitializeComponent();
        }

        private void FormGestionPersonal_Load(object sender, EventArgs e)
        {

        }

        private void AbrirFormularioEnPanel(Form formulario)
        {

            // Configurar el formulario
            if (panelPrincipal2.Controls.Count > 0)
            {
                panelPrincipal2.Controls.RemoveAt(0);
            }
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.TopLevel = false;
            formulario.Dock = DockStyle.Fill;
            panelPrincipal2.Controls.Add(formulario);
            panelPrincipal2.Tag = panelPrincipal2;
            formulario.Show();
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            FormRoles nuevoFormulario = new FormRoles(); // Crear una instancia del formulario
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void btnPuestos_Click(object sender, EventArgs e)
        {
            FormPuestos nuevoFormulario = new FormPuestos();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            FormUsuarios nuevoFormulario = new FormUsuarios(this);
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            FormEmpleados nuevoFormulario = new FormEmpleados(this, UsuarioActualID);
            AbrirFormularioEnPanel(nuevoFormulario);
        }
    }
}
