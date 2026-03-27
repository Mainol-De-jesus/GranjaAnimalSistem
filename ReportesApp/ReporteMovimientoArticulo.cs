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
    public partial class ReporteMovimientoArticulo : Form
    {
        public ReporteMovimientoArticulo()
        {
            InitializeComponent();
        }

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void ReporteMovimientoArticulo_Load(object sender, EventArgs e)
        {

            this.reportViewerMovimiento.RefreshReport();
            cmbArticulo.DataSource = db.Articulo.ToList();
            cmbArticulo.DisplayMember = "Nombre";
            cmbArticulo.ValueMember = "ArticuloID";
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            int articuloId = Convert.ToInt32(cmbArticulo.SelectedValue);
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            // ENTRADAS
            var entradas = (from de in db.DetalleEntrada
                            join entrada in db.EntradaAlmacen on de.EntradaID equals entrada.EntradaID
                            join a in db.Articulo on de.ArticuloID equals a.ArticuloID
                            join u in db.Usuarios on entrada.UsuarioID equals u.UsuarioID
                            join ub in db.UbicacionFisica on a.ArticuloID equals ub.ArticuloID
                            join al in db.Almacen on ub.AlmacenID equals al.AlmacenID
                            where de.ArticuloID == articuloId
                                  && entrada.FechaEntrada >= desde
                                  && entrada.FechaEntrada <= hasta
                            select new
                            {
                                Fecha = entrada.FechaEntrada,
                                Tipo = "Entrada",
                                Articulo = a.Nombre,
                                Cantidad = de.Cantidad,
                                Lote = de.Lote,
                                Usuario = u.NombreUsuario,
                                Almacen = al.Nombre
                            });

            // SALIDAS
            var salidas = (from ds in db.DetalleSalida
                           join salida in db.SalidaAlmacen on ds.SalidaID equals salida.SalidaID
                           join a in db.Articulo on ds.ArticuloID equals a.ArticuloID
                           join inv in db.InventarioActual on ds.InventarioID equals inv.InventarioID
                           join u in db.Usuarios on salida.UsuarioID equals u.UsuarioID
                           join ub in db.UbicacionFisica on ds.UbicacionID equals ub.UbicacionID
                           join al in db.Almacen on ub.AlmacenID equals al.AlmacenID
                           where ds.ArticuloID == articuloId
                                 && salida.FechaSalida >= desde
                                 && salida.FechaSalida <= hasta
                           select new
                           {
                               Fecha = salida.FechaSalida,
                               Tipo = "Salida",
                               Articulo = a.Nombre,
                               Cantidad = ds.Cantidad,
                               Lote = inv.Lote,
                               Usuario = u.NombreUsuario,
                               Almacen = al.Nombre
                           });

            // Unir entradas y salidas
            var movimientos = entradas.Concat(salidas).OrderBy(m => m.Fecha).ToList();

            // Mapear al DataSet tipado
            DataSetMovimiento dsReporte = new DataSetMovimiento();

            foreach (var item in movimientos)
            {
                var row = dsReporte.MovimientoArticulo.NewMovimientoArticuloRow();
                row.Fecha = item.Fecha ?? DateTime.MinValue;
                row.TipoMovimiento = item.Tipo;
                row.Articulo = item.Articulo;
                row.Cantidad = item.Cantidad;
                row.Lote = item.Lote;
                row.Usuario = item.Usuario;
                row.Almacen = item.Almacen;
                dsReporte.MovimientoArticulo.Rows.Add(row);
            }

            ReportDataSource rds = new ReportDataSource("MovimientoArticuloDS", dsReporte.Tables["MovimientoArticulo"]);
            reportViewerMovimiento.LocalReport.DataSources.Clear();
            reportViewerMovimiento.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteMovimientoArticulo.rdlc";
            reportViewerMovimiento.LocalReport.DataSources.Add(rds);
            reportViewerMovimiento.RefreshReport();
        }
    }
    }

