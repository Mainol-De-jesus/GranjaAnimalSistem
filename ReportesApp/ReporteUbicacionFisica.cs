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
    public partial class ReporteUbicacionFisica : Form
    {
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public ReporteUbicacionFisica()
        {
            InitializeComponent();
        }

        private void ReporteUbicacionFisica_Load(object sender, EventArgs e)
        {
            CargarReporteUbicacionFisica();
            this.reportViewerUbicacion.RefreshReport();
        }

        private void CargarReporteUbicacionFisica()
        {
            var ubicaciones = (from u in db.UbicacionFisica
                               join a in db.Articulo on u.ArticuloID equals a.ArticuloID
                               join al in db.Almacen on u.AlmacenID equals al.AlmacenID
                               select new
                               {
                                   Articulo = a.Nombre,
                                   Almacen = al.Nombre,
                                   Zona = u.Zona,
                                   Pasillo = u.Pasillo,
                                   Estanteria = u.Estanteria,
                                   Nivel = u.Nivel,
                                   Celda = u.Celda
                               }).ToList();

            DataSetUbicacion ds = new DataSetUbicacion();

            foreach (var item in ubicaciones)
            {
                var row = ds.UbicacionFisica.NewUbicacionFisicaRow();
                row.Articulo = item.Articulo;
                row.Almacen = item.Almacen;
                row.Zona = item.Zona;
                row.Pasillo = item.Pasillo;
                row.Estanteria = item.Estanteria;
                row.Nivel = item.Nivel;
                row.Celda = item.Celda;
                ds.UbicacionFisica.Rows.Add(row);
            }

            ReportDataSource rds = new ReportDataSource("UbicacionFisica", ds.Tables["UbicacionFisica"]);
            reportViewerUbicacion.LocalReport.DataSources.Clear();
            reportViewerUbicacion.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteUbicacionFisica.rdlc";
            reportViewerUbicacion.LocalReport.DataSources.Add(rds);
            reportViewerUbicacion.RefreshReport();
        }

    }
}
