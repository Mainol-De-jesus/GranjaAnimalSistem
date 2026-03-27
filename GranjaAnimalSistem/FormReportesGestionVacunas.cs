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
    public partial class FormReportesGestionVacunas : Form
    {
        public FormReportesGestionVacunas()
        {
            InitializeComponent();
        }

        private void btnCatalogo_Click(object sender, EventArgs e)
        {
            FormCatalogoVacunas form = new FormCatalogoVacunas();
            form.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            VacunasPorUsuario form = new VacunasPorUsuario();
            form.ShowDialog();
        }

        private void btnUsoFar_Click(object sender, EventArgs e)
        {
            FormUsoArticulos form = new FormUsoArticulos();
            form.ShowDialog();
        }

        private void btnResumenVacunaEspecie_Click(object sender, EventArgs e)
        {
            FormReporteResumenVacunaEspecie form = new FormReporteResumenVacunaEspecie();
            form.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormProximasVacunas form = new FormProximasVacunas();
            form.ShowDialog();
        }

        private void btnHistorialVaunacion_Click(object sender, EventArgs e)
        {
            int animalIdSeleccionado = 16; // Puedes obtenerlo desde un ComboBox o tabla
            FormReporteHistorialVacunacion form = new FormReporteHistorialVacunacion(animalIdSeleccionado);
            form.ShowDialog();
        }
    }
}
