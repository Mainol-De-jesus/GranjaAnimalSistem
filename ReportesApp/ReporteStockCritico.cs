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
    public partial class ReporteStockCritico : Form
    {
        public ReporteStockCritico()
        {
            InitializeComponent();
        }

        public static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void ReporteStockCritico_Load(object sender, EventArgs e)
        {
            GenerarReporte();
            this.reportViewerCritico.RefreshReport();
        }

        public void GenerarReporte()
        {
            var criticos = (from inv in db.InventarioActual
                            join a in db.Articulo on inv.ArticuloID equals a.ArticuloID
                            where inv.CantidadDisponible < a.StockMinimo
                            select new
                            {
                                Articulo = a.Nombre,
                                CantidadDisponible = inv.CantidadDisponible,
                                StockMinimo = a.StockMinimo,
                                FechaVencimiento = inv.FechaVencimiento,
                                Lote = inv.Lote,
                                FechaActualizacion = inv.FechaUltimaActualizacion
                            }).ToList();

            DataSetStockCritico ds = new DataSetStockCritico();

            foreach (var item in criticos)
            {
                var row = ds.StockCritico.NewStockCriticoRow();
                row.Articulo = item.Articulo;
                row.CantidadDisponible = item.CantidadDisponible;
                row.SockMinimo = item.StockMinimo;
                row.FechaVencimiento = item.FechaVencimiento;
                row.Lote = item.Lote ?? "";
                row.FechaActualizacion = item.FechaActualizacion.Value;
                ds.StockCritico.Rows.Add(row);
            }

            ReportDataSource rds = new ReportDataSource("StockCriticoDS", ds.Tables["StockCritico"]);
            reportViewerCritico.LocalReport.DataSources.Clear();
            reportViewerCritico.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteStockCritico.rdlc";
            reportViewerCritico.LocalReport.DataSources.Add(rds);
            reportViewerCritico.RefreshReport();
        }
    }
}
