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
    public partial class FormReporteInventario : Form
    {
        public FormReporteInventario()
        {
            InitializeComponent();
        }

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormReporteInventario_Load(object sender, EventArgs e)
        {

            this.reportViewerInventario.RefreshReport();
            CargarReporteInventario();
        }


        private void CargarReporteInventario()
        {
            var inventario = (from i in db.InventarioActual
                              join a in db.Articulo on i.ArticuloID equals a.ArticuloID
                              select new
                              {
                                  i.InventarioID,
                                  Articulo = a.Nombre,
                                  i.Lote,
                                  CantidadDisponible = i.CantidadDisponible,
                                  i.FechaVencimiento,
                                  StockMinimo = a.StockMinimo,
                                  StockMaximo = a.StockMaximo,
                                  FechaActualizacion = i.FechaUltimaActualizacion
                              }).ToList();

            DataSetInventarioActual ds = new DataSetInventarioActual();

            foreach (var item in inventario)
            {
                var row = ds.InventarioActual.NewInventarioActualRow();
                row.InventarioID = item.InventarioID;
                row.Articulo = item.Articulo;
                row.Lote = item.Lote;
                row.CantidadDisponible = (short)item.CantidadDisponible;
                row.FechaVencimiento = (DateTime)item.FechaVencimiento;
                row.StockMinimo = (short)item.StockMinimo;
                row.StockMaximo = (short)item.StockMaximo;
                row.FechaActualizacion = (DateTime)item.FechaActualizacion;
                ds.InventarioActual.Rows.Add(row);
            }

            ReportDataSource rds = new ReportDataSource("InventarioActual", ds.Tables["InventarioActual"]);
            reportViewerInventario.LocalReport.DataSources.Clear();
            reportViewerInventario.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteInventarioActual.rdlc";
            reportViewerInventario.LocalReport.DataSources.Add(rds);
            reportViewerInventario.RefreshReport();
        }
    }
}
