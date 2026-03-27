using BLL;
using DALL;
using DALL.Models;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReportesApp
{
    public partial class FormReporteCompras : Form
    {
        public FormReporteCompras()
        {
            InitializeComponent();
        }

        private void FormReporteCompras_Load(object sender, EventArgs e)
        {

            this.reportViewerCompras.RefreshReport();

            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today;
            reportViewerCompras.RefreshReport();
        }


        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void CargarReporteCompras()
        {
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddTicks(-1);

            // Consulta con Join usando LINQ
            var compras = (from c in db.CompraArticulos
                           join p in db.Proveedor on c.ProveedorID equals p.ProveedorID
                           where c.FechaCompra >= desde && c.FechaCompra <= hasta
                           select new
                           {
                               NombreProveedor = p.Nombre,
                               FechaCompra = c.FechaCompra,
                               IDFactura = c.IDFactura,
                               TotalCompra = c.TotalCompra
                           }).ToList();

            // Crear DataTable compatible con el ReportViewer
            DataSetCompras ds = new DataSetCompras();

            foreach (var compra in compras)
            {
                var row = ds.ComprasPorProveedor.NewComprasPorProveedorRow();
                row.NombreProveedor = compra.NombreProveedor;
                row.FechaCompra = compra.FechaCompra ?? DateTime.MinValue;
                row.IDFactura = compra.IDFactura;
                row.MontoTotal = (decimal)(compra.TotalCompra ?? 0m);
                ds.ComprasPorProveedor.Rows.Add(row);
            }

            // Obtener datos de la Empresa
            string nombreEmpresa = ConfiguracionBLL.ObtenerNombreEmpresa();
            string direccion = ConfiguracionBLL.ObtenerDireccion();
            string contacto = ConfiguracionBLL.ObtenerContacto();
            string rnc = ConfiguracionBLL.ObtenerRNC();
            string fechaEmision = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            string usuarioEmisor = SesionActual.UsuarioActual?.NombreUsuario ?? "Usuario no identificado";
            string pieDePagina = $"© {DateTime.Now.Year} {nombreEmpresa}. Todos los derechos reservados.";

            // Obtener el logo desde la base de datos
            byte[] logoBytes = ConfiguracionDAL.ObtenerLogo();

            // Agregar el Logo al DataSet (ConfiguracionEmpresa)
            var rowConfig = ds.ConfiguracionEmpresa.NewConfiguracionEmpresaRow();
            rowConfig.Logo = logoBytes != null ? logoBytes : new byte[0]; // Prevenir null
            ds.ConfiguracionEmpresa.Rows.Add(rowConfig);

            // Configurar Parámetros del Reporte
            ReportParameter[] parametros = new ReportParameter[]
            {
                new ReportParameter("NombreEmpresa", nombreEmpresa),
                new ReportParameter("DireccionEmpresa", direccion),
                new ReportParameter("ContactoEmpresa", contacto),
                new ReportParameter("RNCEmpresa", rnc),
                new ReportParameter("FechaEmision", fechaEmision),
                new ReportParameter("UsuarioEmisor", usuarioEmisor),
                new ReportParameter("PieDePagina", pieDePagina)
            };

            // Cargar los DataSources al ReportViewer
            ReportDataSource rdsCompras = new ReportDataSource("ComprasPorProveedor", ds.Tables["ComprasPorProveedor"]);
            ReportDataSource rdsLogo = new ReportDataSource("ConfiguracionEmpresa", ds.Tables["ConfiguracionEmpresa"]);

            reportViewerCompras.LocalReport.DataSources.Clear();
            reportViewerCompras.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteComprasProveedor.rdlc";
            reportViewerCompras.LocalReport.DataSources.Add(rdsCompras);
            reportViewerCompras.LocalReport.DataSources.Add(rdsLogo);

            // Asignar los parámetros al Reporte
            reportViewerCompras.LocalReport.SetParameters(parametros);

            // Refrescar el Reporte
            reportViewerCompras.RefreshReport();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarReporteCompras();
        }
    }
}
