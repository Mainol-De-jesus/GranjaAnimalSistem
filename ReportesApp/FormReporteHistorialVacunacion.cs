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
    public partial class FormReporteHistorialVacunacion : Form
    {
        private int _animalId;
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public FormReporteHistorialVacunacion(int animalId)
        {
            InitializeComponent();
            _animalId = animalId;
        }

        private void FormReporteHistorialVacunacion_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
            this.reportViewer1.RefreshReport();
            CargarReporte();

        }


        private void CargarReporte()
        {
            // Obtener historial de vacunación
            var datos = (from av in db.AplicarVacuna
                         join dv in db.DetalleVacuna on av.DetalleVacunaID equals dv.DetalleVacunaID
                         join v in db.Vacuna on dv.VacunaID equals v.VacunaID
                         join a in db.Animal on av.AnimalID equals a.AnimalID
                         join e in db.Especie on v.EspecieID equals e.EspecieID
                         where a.AnimalID == _animalId
                         select new
                         {
                             AnimalID = a.AnimalID,
                             Especie = e.NombreEspecie,
                             NombreVacuna = v.NombreVacuna,
                             FechaAplicacion = av.FechaAplicacion,
                             FechaProximaAplicacion = av.FechaProximaAplicacion,
                             Administracion = dv.ViaAdministracion,
                             Observaciones = av.Observaciones
                         }).ToList();

            // Llenar tabla tipada
            DsHistorialVacunacion.DtHistorialDataTable tabla = new DsHistorialVacunacion.DtHistorialDataTable();
            foreach (var item in datos)
            {
                tabla.AddDtHistorialRow(
                    item.AnimalID.ToString(),
                    item.Especie,
                    item.NombreVacuna,
                    item.FechaAplicacion.ToString("yyyy-MM-dd"),
                    (item.FechaProximaAplicacion ?? DateTime.MinValue).ToString("yyyy-MM-dd"),
                    item.Administracion,
                    item.Observaciones ?? ""
                );
            }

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

            // Configurar el ReportViewer
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteHistorialVacunacion.rdlc";
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DtHistorial", (DataTable)tabla));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("ConfiguracionEmpresa", (DataTable)dtConfiguracion));
            reportViewer1.LocalReport.SetParameters(parametros);
            reportViewer1.RefreshReport();
        }
    }
}
