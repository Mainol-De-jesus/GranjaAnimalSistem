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
    public partial class FormUsoArticulos : Form
    {
        public FormUsoArticulos()
        {
            InitializeComponent();
        }

        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormUsoArticulos_Load(object sender, EventArgs e)
        {
            this.reportViewer1.RefreshReport();
           
            dtpDesde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpHasta.Value = DateTime.Today;

            CargarArticulosVacuna();
        }

        private void CargarArticulosVacuna()
        {
            var articulosVacuna = (from ar in db.Articulo
                                   join ta in db.TipoArticulo on ar.TipoArticuloID equals ta.TipoArticuloID
                                   where ta.NombreArticulo == "Vacuna"
                                   select new
                                   {
                                       ar.ArticuloID,
                                       ar.Nombre
                                   }).ToList();

            cmbTipoArticulo.DataSource = articulosVacuna;
            cmbTipoArticulo.DisplayMember = "NombreArticulo";
            cmbTipoArticulo.ValueMember = "ArticuloID";
        }


        private void CargarReporteUsoArticuloIndividual(DateTime desde, DateTime hasta, int articuloID)
        {
            try
            {
                var datos = (from av in db.AplicarVacuna
                             join ar in db.Articulo on av.ArticuloID equals ar.ArticuloID
                             where av.FechaAplicacion >= desde &&
                                   av.FechaAplicacion <= hasta &&
                                   av.ArticuloID == articuloID
                             group ar by ar.Nombre into g
                             select new
                             {
                                 NombreArticulo = g.Key,
                                 VecesUsado = g.Count()
                             }).ToList();


                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteUsoArticulos.rdlc";

                ReportDataSource rds = new ReportDataSource("ArticulosUsados", datos);
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el reporte: " + ex.Message);
            }
        }


        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            if (cmbTipoArticulo.SelectedValue is int articuloID)
            {
                CargarReporteUsoArticuloIndividual(desde, hasta, articuloID);
            }
            else
            {
                MessageBox.Show("Selecciona un artículo válido.");
            }
        }
    }
}
