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
    public partial class VacunasPorUsuario : Form
    {
        public VacunasPorUsuario()
        {
            InitializeComponent();
        }

        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void VacunasPorUsuario_Load(object sender, EventArgs e)
        {
            this.reportViewer1.RefreshReport();
            CargarVacunasPorUsuario();
        }


        private void CargarVacunasPorUsuario()
        {
            try
            {
                var datos = (from av in db.AplicarVacuna
                             join dv in db.DetalleVacuna on av.DetalleVacunaID equals dv.DetalleVacunaID
                             join v in db.Vacuna on dv.VacunaID equals v.VacunaID
                             join enf in db.Enfermedades on v.EnfermedadID equals enf.EnfermedadID
                             join ar in db.Articulo on av.ArticuloID equals ar.ArticuloID
                             join u in db.Usuarios on av.UsuarioID equals u.UsuarioID
                             select new
                             {
                                 Usuario = u.NombreUsuario,
                                 NombreVacuna = v.NombreVacuna,
                                 Enfermedad = enf.NombreEnfermedad,
                                 FechaAplicacion = av.FechaAplicacion,
                                 FechaRegistro = av.FechaRegistro,
                                 NombreArticulo = ar.Nombre,
                                 Dosis = dv.Dosis
                             }).ToList();

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteVacunasPorUsuario.rdlc";

                ReportDataSource rds = new ReportDataSource("VacunasUsuario", datos);
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el reporte: " + ex.Message);
            }
        }

    }
}
