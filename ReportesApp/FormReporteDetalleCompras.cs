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
    public partial class FormReporteDetalleCompras : Form
    {
        public FormReporteDetalleCompras()
        {
            InitializeComponent();
        }

        private void FormReporteDetalleCompras_Load(object sender, EventArgs e)
        {
            this.reportViewerCompras.RefreshReport();
        }

        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void CargarReporteDetalleCompras()
        {
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddTicks(-1);

            var detalles = (from d in db.DetalleComprasArticulos
                            join c in db.CompraArticulos on d.CompraArticuloID equals c.CompraArticuloID
                            join a in db.Articulo on d.ArticuloID equals a.ArticuloID
                            where c.FechaCompra >= desde && c.FechaCompra <= hasta
                            select new
                            {
                                Articulo = a.Nombre,
                                FechaCompra = c.FechaCompra,
                                Cantidad = d.Cantidad ?? 0,
                                PrecioUnitario = d.PrecioUnitario ?? 0
                            }).ToList();

            DataSetDetalleCompras ds = new DataSetDetalleCompras();

            foreach (var item in detalles)
            {
                var row = ds.DetalleComprasArticulo.NewDetalleComprasArticuloRow();
                row.Articulo = item.Articulo;
                row.FechaCompra = item.FechaCompra ?? DateTime.MinValue;
                row.Cantidad = item.Cantidad;
                row.PrecioUnitario = item.PrecioUnitario;
                ds.DetalleComprasArticulo.Rows.Add(row);
            }

            ReportDataSource rds = new ReportDataSource("DetalleComprasArticulo", ds.Tables["DetalleComprasArticulo"]);
            reportViewerCompras.LocalReport.DataSources.Clear();
            reportViewerCompras.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteDetalleComprasArticulo.rdlc";
            reportViewerCompras.LocalReport.DataSources.Add(rds);
            reportViewerCompras.RefreshReport();
        }

        private void btnRenerarReporte_Click(object sender, EventArgs e)
        {
            CargarReporteDetalleCompras();
        }
    }
}
