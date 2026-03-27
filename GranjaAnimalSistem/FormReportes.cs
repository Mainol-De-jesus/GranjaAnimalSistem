using ReportesApp;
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
    public partial class FormReportes : Form
    {
        public FormReportes()
        {
            InitializeComponent();
        }

        private void FormReportes_Load(object sender, EventArgs e)
        {

        }


        private void AbrirFormularioEnPanel(Form formulario)
        {

            // Configurar el formulario
            if (panelCentral.Controls.Count > 0)
            {
                panelCentral.Controls.RemoveAt(0);
            }
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.TopLevel = false;
            formulario.Dock = DockStyle.Fill;
            panelCentral.Controls.Add(formulario);
            panelCentral.Tag = panelCentral;
            formulario.Show();
        }

        private void btnGestionVacunas_Click(object sender, EventArgs e)
        {
            FormReportesGestionVacunas nuevoFormulario = new FormReportesGestionVacunas();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void guna2TileButton2_Click(object sender, EventArgs e)
        {
            FormReportesGestionSalud nuevoFormulario = new FormReportesGestionSalud();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void btnGestionAlmacen_Click(object sender, EventArgs e)
        {
            FormGestionAlmacenCompras nuevoFormulario = new FormGestionAlmacenCompras();
            AbrirFormularioEnPanel(nuevoFormulario);
        }
    }
 
} 
