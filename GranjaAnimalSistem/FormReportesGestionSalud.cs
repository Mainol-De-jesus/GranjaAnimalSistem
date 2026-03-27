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
    public partial class FormReportesGestionSalud : Form
    {
        public FormReportesGestionSalud()
        {
            InitializeComponent();
        }

        private void btnAnimalesTratados_Click(object sender, EventArgs e)
        {
            FormReporteAnimalesTratados frm = new FormReporteAnimalesTratados();
            frm.ShowDialog(); // El formulario ya carga el reporte al abrir
        }

        private void btnHistorialClinico_Click(object sender, EventArgs e)
        {
            FormReporteHistorialClinicoAnimal frm = new FormReporteHistorialClinicoAnimal();
            frm.ShowDialog();
        }

        private void btnDiagnosticos_Click(object sender, EventArgs e)
        {
            FormDiagnosticosPorPeriodo frm = new FormDiagnosticosPorPeriodo();
            frm.ShowDialog();
        }
    }
}
