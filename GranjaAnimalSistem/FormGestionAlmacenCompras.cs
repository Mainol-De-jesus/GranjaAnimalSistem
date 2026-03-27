using ReportesApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FormGestionAlmacenCompras : Form
    {
        public FormGestionAlmacenCompras()
        {
            InitializeComponent();
        }

        private void btnComprasProveedor_Click(object sender, EventArgs e)
        {
            FormReporteCompras form = new FormReporteCompras();
            form.ShowDialog();
        }

        private void guna2TileButton1_Click(object sender, EventArgs e)
        {
            FormReporteDetalleCompras form = new FormReporteDetalleCompras();
            form.ShowDialog();
        }

        private void btnEntradaAlmacen_Click(object sender, EventArgs e)
        {
            FormEntradasAlmacen form = new FormEntradasAlmacen();
            form.ShowDialog();
        }

        private void btnSalidasAlmacen_Click(object sender, EventArgs e)
        {
            FormReportesSalidasAlmacen form = new FormReportesSalidasAlmacen();
            form.ShowDialog();
        }

        private void btnInventarioActual_Click(object sender, EventArgs e)
        {
            FormReporteInventario form = new FormReporteInventario();
            form.ShowDialog();
        }

        private void btnUbicacionArticulos_Click(object sender, EventArgs e)
        {
            ReporteUbicacionFisica form = new ReporteUbicacionFisica();
            form.ShowDialog();
        }

        private void btnArticulosVencimiento_Click(object sender, EventArgs e)
        {
            ReporteArticulosVencimiento form = new ReporteArticulosVencimiento();
            form.ShowDialog();
        }

        private void btnMovimientos_Click(object sender, EventArgs e)
        {
            ReporteMovimientoArticulo form = new ReporteMovimientoArticulo();
            form.ShowDialog();
        }

        private void btnActividades_Click(object sender, EventArgs e)
        {
            ReporteActividadesUsuario form = new ReporteActividadesUsuario();
            form.ShowDialog();
        }

        private void btnVariacionesStock_Click(object sender, EventArgs e)
        {
            ReporteVariacionesStock form = new ReporteVariacionesStock();
            form.ShowDialog();
        }

        private void btnReporteComprasPeriodos_Click(object sender, EventArgs e)
        {
            ReporteComprasPeriodo form = new ReporteComprasPeriodo();
            form.ShowDialog();
        }

        private void btnStockCritico_Click(object sender, EventArgs e)
        {
            ReporteStockCritico form = new ReporteStockCritico();
            form.ShowDialog();
        }
    }
}
