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
    public partial class ReporteComprasPeriodo : Form
    {
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public ReporteComprasPeriodo()
        {
            InitializeComponent();
        }

        private void ReporteComprasPeriodo_Load(object sender, EventArgs e)
        {

            this.reportViewerCompras.RefreshReport();
        }

        private void btnGenrar_Click(object sender, EventArgs e)
        {
            DateTime desde = dtpInicio.Value.Date;
            DateTime hasta = dtpFin.Value.Date;

            var comprasRaw = (from entradaDet in db.DetalleEntrada
                              join entrada in db.EntradaAlmacen on entradaDet.EntradaID equals entrada.EntradaID
                              join articulo in db.Articulo on entradaDet.ArticuloID equals articulo.ArticuloID
                              where entrada.FechaEntrada >= desde && entrada.FechaEntrada <= hasta
                              select new
                              {
                                  Articulo = articulo.Nombre,
                                  FechaCompra = entrada.FechaEntrada,
                                  Cantidad = entradaDet.Cantidad,
                                  Lote = entradaDet.Lote
                              }).ToList(); // <-- Aquí termina la parte que puede traducir EF a SQL

            // Luego enriqueces los datos manualmente
            var compras = comprasRaw.Select(item => new
            {
                item.Articulo,
                item.FechaCompra,
                item.Cantidad,
                item.Lote,
                Mes = item.FechaCompra?.ToString("MMMM", new System.Globalization.CultureInfo("es-ES")) ?? "Sin Mes",
                Año = item.FechaCompra?.Year ?? 0
            }).OrderBy(c => c.FechaCompra).ToList();



            DataSetComprasPorPeriodo ds = new DataSetComprasPorPeriodo();

            foreach (var item in compras)
            {
                var row = ds.ComprasPorPeriodo.NewComprasPorPeriodoRow();
                row.Articulo = item.Articulo;
                row.FechaCompra = item.FechaCompra ?? DateTime.MinValue;
                row.Cantidad = item.Cantidad;
                row.Lote = item.Lote ?? "";
                row.Mes = item.Mes;
                row.Año = item.Año;
                ds.ComprasPorPeriodo.Rows.Add(row);
            }

            ReportDataSource rds = new ReportDataSource("ComprasMensualesDS", ds.Tables["ComprasPorPeriodo"]);
            reportViewerCompras.LocalReport.DataSources.Clear();
            reportViewerCompras.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteComprasMensuales.rdlc";
            reportViewerCompras.LocalReport.DataSources.Add(rds);
            reportViewerCompras.RefreshReport();

        }
    }
}
