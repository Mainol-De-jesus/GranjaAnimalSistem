using DALL.Models;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReportesApp
{
    public partial class FormReporteResumenVacunaEspecie : Form
    {
        public FormReporteResumenVacunaEspecie()
        {
            InitializeComponent();
        }

        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormReporteResumenVacunaEspecie_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
            CargarResumenVacunacionPorEspecie();
        }

        private void CargarResumenVacunacionPorEspecie()
        {
            try
            {
                // Consulta LINQ agrupada por especie
                var resumen = (from av in db.AplicarVacuna
                               join dv in db.DetalleVacuna on av.DetalleVacunaID equals dv.DetalleVacunaID
                               join v in db.Vacuna on dv.VacunaID equals v.VacunaID
                               join e in db.Especie on v.EspecieID equals e.EspecieID
                               group e by e.NombreEspecie into g
                               select new
                               {
                                   Especie = g.Key,
                                   TotalVacunasAplicadas = g.Count()
                               }).ToList();

                // Limpieza y configuración del ReportViewer
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteResumenVacunacionEspecie.rdlc";

                ReportDataSource rds = new ReportDataSource("ResumenEspecie", resumen);
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el resumen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
