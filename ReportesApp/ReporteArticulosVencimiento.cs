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
    public partial class ReporteArticulosVencimiento : Form
    {
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public ReporteArticulosVencimiento()
        {
            InitializeComponent();
        }

        private void ReporteArticulosVencimiento_Load(object sender, EventArgs e)
        {

            this.reportViewerVencimiento.RefreshReport();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            DateTime fechaInicio = dtpInicio.Value.Date;
            DateTime fechaFin = dtpFin.Value.Date;

            var proximos = (from i in db.InventarioActual
                            join a in db.Articulo on i.ArticuloID equals a.ArticuloID
                            join u in db.UbicacionFisica on a.ArticuloID equals u.ArticuloID
                            join al in db.Almacen on u.AlmacenID equals al.AlmacenID
                            where i.FechaVencimiento >= fechaInicio && i.FechaVencimiento <= fechaFin
                            select new
                            {
                                Articulo = a.Nombre,
                                i.FechaVencimiento,
                                Cantidad = i.CantidadDisponible,
                                i.Lote,
                                Almacen = al.Nombre,
                                Zona = u.Zona
                            }).ToList();

            DataSetVencimiento ds = new DataSetVencimiento();

            foreach (var item in proximos)
            {
                var row = ds.ArticulosVencimiento.NewArticulosVencimientoRow();
                row.Articulo = item.Articulo;
                row.FechaVencimiento = item.FechaVencimiento;
                row.Cantidad = item.Cantidad;
                row.Lote = item.Lote;
                row.Almacen = item.Almacen;
                row.Zona = item.Zona;
                ds.ArticulosVencimiento.Rows.Add(row);
            }

            ReportDataSource rds = new ReportDataSource("ArticulosVencimientoDS", ds.Tables["ArticulosVencimiento"]);
            reportViewerVencimiento.LocalReport.DataSources.Clear();
            reportViewerVencimiento.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteVencimiento.rdlc";
            reportViewerVencimiento.LocalReport.DataSources.Add(rds);
            reportViewerVencimiento.RefreshReport();
        }
    }
}
