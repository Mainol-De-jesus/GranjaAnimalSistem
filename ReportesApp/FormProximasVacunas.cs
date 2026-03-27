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
    public partial class FormProximasVacunas : Form
    {
        public FormProximasVacunas()
        {
            InitializeComponent();
        }
         GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormProximasVacunas_Load(object sender, EventArgs e)
        {
            this.reportViewer1.RefreshReport();
        }


        private void CargarReporte()
        {
            try
            {
                DateTime desde = dtpDesde.Value.Date;
                DateTime hasta = dtpHasta.Value.Date;

                // Consulta LINQ para obtener las próximas vacunaciones en 30 días
                var datos = (from av in db.AplicarVacuna
                             join dv in db.DetalleVacuna on av.DetalleVacunaID equals dv.DetalleVacunaID
                             join v in db.Vacuna on dv.VacunaID equals v.VacunaID
                             join a in db.Animal on av.AnimalID equals a.AnimalID
                             where av.FechaProximaAplicacion >= desde &&
                                   av.FechaProximaAplicacion <= hasta

                             select new
                             {
                                 AnimalID = a.AnimalID,
                                 NombreVacuna = v.NombreVacuna,
                                 FechaProximaAplicacion = av.FechaProximaAplicacion
                             }).ToList();

                // Datos institucionales
                string nombreEmpresa = ConfiguracionBLL.ObtenerNombreEmpresa();
                string direccion = ConfiguracionBLL.ObtenerDireccion();
                string contacto = ConfiguracionBLL.ObtenerContacto();
                string rnc = ConfiguracionBLL.ObtenerRNC();
                string fechaEmision = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                string usuarioEmisor = SesionActual.UsuarioActual?.NombreUsuario ?? "Usuario no identificado";
                string pieDePagina = $"© {DateTime.Now.Year} {nombreEmpresa}. Todos los derechos reservados.";

                byte[] logoBytes = ConfiguracionDAL.ObtenerLogo();
                var dtConfiguracion = new DsCatalogoVacunas.ConfiguracionEmpresaDataTable();
                var rowConfig = dtConfiguracion.NewConfiguracionEmpresaRow();
                rowConfig.Logo = logoBytes ?? new byte[0];
                dtConfiguracion.Rows.Add(rowConfig);

                // Parámetros del reporte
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

                // Limpia los datos previos
                reportViewer1.LocalReport.DataSources.Clear();

                // Establece el path del reporte RDLC
                reportViewer1.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteProximasVacunas.rdlc";
                // Asegúrate de que la ruta sea correcta o usa ruta absoluta si no funciona

                // Asigna la fuente de datos al reporte
                ReportDataSource rds = new ReportDataSource("ProximasVacunas", datos);
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("ConfiguracionEmpresa", (DataTable)dtConfiguracion));
                reportViewer1.LocalReport.SetParameters(parametros);
                reportViewer1.LocalReport.DataSources.Add(rds);

                // Refresca el reporte
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el reporte: " + ex.Message);
            }
        }

        private void btnRenerarReporte_Click(object sender, EventArgs e)
        {
            CargarReporte();
        }
    }
}
