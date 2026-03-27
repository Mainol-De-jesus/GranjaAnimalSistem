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
    public partial class FormEntradasAlmacen : Form
    {
        public FormEntradasAlmacen()
        {
            InitializeComponent();
        }

        private void FormEntradasAlmacen_Load(object sender, EventArgs e)
        {

            this.reportViewerEntradas.RefreshReport();
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today;
        }

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        private void CargarReporteEntradas()
        {
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddTicks(-1);

            var entradas = (from d in db.DetalleEntrada
                            join e in db.EntradaAlmacen on d.EntradaID equals e.EntradaID
                            join a in db.Articulo on d.ArticuloID equals a.ArticuloID
                            where e.FechaEntrada >= desde && e.FechaEntrada <= hasta
                            select new
                            {
                                EntradaID = e.EntradaID,
                                FechaEntrada = e.FechaEntrada,
                                Usuario = e.Usuarios.NombreUsuario,
                                Articulo = a.Nombre,
                                Cantidad = d.Cantidad,
                                Lote = d.Lote,
                                Presentacion = d.Presentacion,
                                FechaVencimiento = d.FechaVencimiento,
                            }).ToList();

            DataSetEntradasAlmacen ds = new DataSetEntradasAlmacen();

            foreach (var item in entradas)
            {
                var row = ds.EntradasAlmacen.NewEntradasAlmacenRow();
                row.EntradaID = (short)item.EntradaID;
                row.FechaEntrada = (DateTime)item.FechaEntrada;
                row.Usuario = item.Usuario.ToString();
                row.Articulo = item.Articulo;
                row.Cantidad = item.Cantidad;
                row.Lote = item.Lote;
                row.Presentacion = item.Presentacion;
                row.FechaVencimiento = (DateTime)item.FechaVencimiento;
                ds.EntradasAlmacen.Rows.Add(row);
            }

            ReportDataSource rds = new ReportDataSource("EntradasAlmacen", ds.Tables["EntradasAlmacen"]);
            reportViewerEntradas.LocalReport.DataSources.Clear();
            reportViewerEntradas.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteEntradasAlmacen.rdlc";
            reportViewerEntradas.LocalReport.DataSources.Add(rds);
            reportViewerEntradas.RefreshReport();
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            CargarReporteEntradas();
        }
    }
}
