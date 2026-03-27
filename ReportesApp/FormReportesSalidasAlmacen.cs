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
    public partial class FormReportesSalidasAlmacen : Form
    {
        public FormReportesSalidasAlmacen()
        {
            InitializeComponent();
        }

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormReportesSalidasAlmacen_Load(object sender, EventArgs e)
        {

            this.reportViewerSalidas.RefreshReport();
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today;
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            CargarReporteSalidas();
        }

        private void CargarReporteSalidas()
        {
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddTicks(-1);

            var salidas = (from d in db.DetalleSalida
                           join s in db.SalidaAlmacen on d.SalidaID equals s.SalidaID
                           join a in db.Articulo on d.ArticuloID equals a.ArticuloID
                           join al in db.Almacen on d.AlmacenID equals al.AlmacenID into almacenes
                           from al in almacenes.DefaultIfEmpty()
                           join u in db.UbicacionFisica on d.UbicacionID equals u.UbicacionID into ubicaciones
                           from u in ubicaciones.DefaultIfEmpty()
                           where s.FechaSalida >= desde && s.FechaSalida <= hasta
                           select new
                           {
                               SalidaID = s.SalidaID,
                               FechaSalida = s.FechaSalida,
                               Usuario = s.Usuarios.NombreUsuario,
                               Articulo = a.Nombre,
                               Cantidad = d.Cantidad,
                               Presentacion = a.Presentacion,
                               NumOrden = s.NumOrden,
                               Lote = d.InventarioActual.Lote,
    
                           }).ToList();

            DataSetSalidasAlmacen ds = new DataSetSalidasAlmacen();

            foreach (var item in salidas)
            {
                var row = ds.SalidasAlmacen.NewSalidasAlmacenRow();
                row.SalidaID = (short)item.SalidaID;
                row.FechaSalida = (DateTime)item.FechaSalida;
                row.Usuario = item.Usuario;
                row.Articulo = item.Articulo;
                row.Cantidad = (short)item.Cantidad;
                row.Presentacion = item.Presentacion;
                row.Lote = item.Lote;
                row.NumOrden = item.NumOrden;
                ds.SalidasAlmacen.Rows.Add(row);
            }

            ReportDataSource rds = new ReportDataSource("SalidasAlmacen", ds.Tables["SalidasAlmacen"]);
            reportViewerSalidas.LocalReport.DataSources.Clear();
            reportViewerSalidas.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteSalidasAlmacen.rdlc";
            reportViewerSalidas.LocalReport.DataSources.Add(rds);
            reportViewerSalidas.RefreshReport();
        }
    }
}
