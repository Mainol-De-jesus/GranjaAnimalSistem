using BLL;
using DALL;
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
    public partial class ReporteActividadesUsuario : Form
    {
        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public ReporteActividadesUsuario()
        {
            InitializeComponent();
        }

        private void ReporteActividadesUsuario_Load(object sender, EventArgs e)
        {

            this.reportViewerActividades.RefreshReport();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            {
                if (!int.TryParse(txtUsuarioID.Text.Trim(), out int usuarioId))
                {
                    MessageBox.Show("Ingrese un ID de usuario válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime inicio = dtpInicio.Value.Date;
                DateTime fin = dtpFin.Value.Date;

                var entradas = (from de in db.DetalleEntrada
                                join entrada in db.EntradaAlmacen on de.EntradaID equals entrada.EntradaID
                                join a in db.Articulo on de.ArticuloID equals a.ArticuloID
                                where entrada.UsuarioID == usuarioId
                                      && entrada.FechaEntrada >= inicio
                                      && entrada.FechaEntrada <= fin
                                select new
                                {
                                    Usuario = entrada.UsuarioID,
                                    Fecha = entrada.FechaEntrada,
                                    Tipo = "Entrada",
                                    Observaciones = entrada.Observaciones,
                                    Articulo = a.Nombre,
                                    Cantidad = de.Cantidad
                                });

                var salidas = (from ds in db.DetalleSalida
                               join salida in db.SalidaAlmacen on ds.SalidaID equals salida.SalidaID
                               join a in db.Articulo on ds.ArticuloID equals a.ArticuloID
                               where salida.UsuarioID == usuarioId
                                     && salida.FechaSalida >= inicio
                                     && salida.FechaSalida <= fin
                               select new
                               {
                                   Usuario = salida.UsuarioID,
                                   Fecha = salida.FechaSalida,
                                   Tipo = "Salida",
                                   Observaciones = salida.Observaciones,
                                   Articulo = a.Nombre,
                                   Cantidad = ds.Cantidad
                               });

                var actividades = entradas.Concat(salidas).OrderBy(a => a.Fecha).ToList();

                DataSetActividades dsReporte = new DataSetActividades();

                foreach (var item in actividades)
                {
                    var row = dsReporte.ActividadesUsuario.NewActividadesUsuarioRow();
                    row.Usuario = item.Usuario.ToString();
                    row.Fecha = item.Fecha ?? DateTime.MinValue;
                    row.TipoActividad = item.Tipo;
                    row.Observaciones = item.Observaciones ?? "";
                    row.Articulo = item.Articulo;
                    row.Cantidad = item.Cantidad;
                    dsReporte.ActividadesUsuario.Rows.Add(row);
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
                var rowConfig = dsReporte.ConfiguracionEmpresa.NewConfiguracionEmpresaRow();
                rowConfig.Logo = logoBytes != null ? logoBytes : new byte[0]; // Prevenir null
                dsReporte.ConfiguracionEmpresa.Rows.Add(rowConfig);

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
                ReportDataSource rdsLogo = new ReportDataSource("ConfiguracionEmpresa", dsReporte.Tables["ConfiguracionEmpresa"]);

                ReportDataSource rds = new ReportDataSource("ActividadesUsuarioDS", dsReporte.Tables["ActividadesUsuario"]);
                reportViewerActividades.LocalReport.DataSources.Clear();
                reportViewerActividades.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteActividadesUsuario.rdlc";
                reportViewerActividades.LocalReport.DataSources.Add(rds);
                reportViewerActividades.LocalReport.DataSources.Add(rdsLogo);

                // Asignar los parámetros al Reporte
                reportViewerActividades.LocalReport.SetParameters(parametros);
                reportViewerActividades.RefreshReport();
            }
        }
    }
}

