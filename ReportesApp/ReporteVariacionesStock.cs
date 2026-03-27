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
    public partial class ReporteVariacionesStock : Form
    {
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public ReporteVariacionesStock()
        {
            InitializeComponent();
        }

        private void ReporteVariacionesStock_Load(object sender, EventArgs e)
        {
            cmbArticulo.DataSource = db.Articulo.ToList();
            cmbArticulo.DisplayMember = "Nombre";
            cmbArticulo.ValueMember = "ArticuloID";

            this.reportViewerVariaciones.RefreshReport();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            int articuloId = Convert.ToInt32(cmbArticulo.SelectedValue);
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            var variaciones = (from i in db.InventarioActual
                               join a in db.Articulo on i.ArticuloID equals a.ArticuloID
                               where i.ArticuloID == articuloId
                                     && i.FechaUltimaActualizacion >= desde
                                     && i.FechaUltimaActualizacion <= hasta
                               orderby i.FechaUltimaActualizacion
                               select new
                               {
                                   Articulo = a.Nombre,
                                   Fecha = i.FechaUltimaActualizacion,
                                   Cantidad = i.CantidadDisponible,
                                   Lote = i.Lote
                               }).ToList();

            DataSetVariacionesStock ds = new DataSetVariacionesStock();
            int cantidadAnterior = 0;

            foreach (var item in variaciones)
            {
                var row = ds.VariacionesStock.NewVariacionesStockRow();
                row.Articulo = item.Articulo;
                row.FechaActualizacion = item.Fecha ?? DateTime.MinValue;
                row.CantidadAntes = cantidadAnterior;
                row.CantidadDespues = item.Cantidad;
                row.Lote = item.Lote ?? "";
                ds.VariacionesStock.Rows.Add(row);

                cantidadAnterior = item.Cantidad;
            }

            ReportDataSource rds = new ReportDataSource("VariacionesStockDS", ds.Tables["VariacionesStock"]);
            reportViewerVariaciones.LocalReport.DataSources.Clear();
            reportViewerVariaciones.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteVariacionesStock.rdlc";
            reportViewerVariaciones.LocalReport.DataSources.Add(rds);
            reportViewerVariaciones.RefreshReport();
        }
    }
}
