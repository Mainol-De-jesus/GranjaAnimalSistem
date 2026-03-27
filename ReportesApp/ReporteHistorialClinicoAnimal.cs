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
    public partial class ReporteHistorialClinicoAnimal : Form
    {
        private int _animalId;

        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public ReporteHistorialClinicoAnimal(int animalId)
        {
            InitializeComponent();
            _animalId = animalId;
        }

        private void ReporteHistorialClinicoAnimal_Load(object sender, EventArgs e)
        {
            var historial = (from diag in db.DiagnosticoAnimal
                             join det in db.DetalleDiagnosticoAnimal on diag.DiagnosticoID equals det.DiagnosticoID
                             join enf in db.Enfermedades on det.EnfermedadID equals enf.EnfermedadID
                             join tipoDiag in db.TipoDiagnostico on det.TipoDiagnosticoID equals tipoDiag.TipoDiagnosticoID into td
                             from tipoDiag in td.DefaultIfEmpty()
                             join trat in db.Tratamiento on diag.DiagnosticoID equals trat.DiagnosticoID into tr
                             from trat in tr.DefaultIfEmpty()
                             join tipoTrat in db.TipoTratamiento on trat.TipoTratamientoID equals tipoTrat.TipoTratamientoID into tt
                             from tipoTrat in tt.DefaultIfEmpty()
                             where diag.AnimalID == _animalId
                             select new
                             {
                                 FechaDiagnostico = diag.FechaDiagnostico,
                                 Enfermedad = enf.NombreEnfermedad,
                                 TipoDiagnostico = tipoDiag != null ? tipoDiag.Nombre : "N/A",
                                 DescripcionDiagnostico = diag.Descripcion,
                                 Tratamiento = tipoTrat != null ? tipoTrat.Nombre : "Sin tratamiento",
                                 EstadoTratamiento = trat != null ? trat.Estado : "N/A",
                                 FechaInicioTratamiento = trat != null ? trat.FechaInicio : (DateTime?)null,
                                 FechaFinTratamiento = trat != null ? trat.FechaFin : (DateTime?)null
                             }).ToList();

            DataSetHistorialClinico ds = new DataSetHistorialClinico();

            foreach (var item in historial)
            {
                var row = ds.HistorialClinico.NewHistorialClinicoRow();
                row.FechaDiagnostico = item.FechaDiagnostico;
                row.Enfermedad = item.Enfermedad;
                row.TipoDiagnostico = item.TipoDiagnostico;
                row.DescripcionDiagnostico = item.DescripcionDiagnostico ?? "";
                row.Tratamiento = item.Tratamiento;
                row.EstadoTratamiento = item.EstadoTratamiento;
                row.FechaInicioTratamiento = item.FechaInicioTratamiento ?? DateTime.MinValue;
                row.FechaFinTratamiento = item.FechaFinTratamiento ?? DateTime.MinValue;
                ds.HistorialClinico.Rows.Add(row);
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

            ReportDataSource rds = new ReportDataSource("HistorialClinicoDS", ds.Tables["HistorialClinico"]);
            reportViewerHistorial.LocalReport.DataSources.Clear();
            reportViewerHistorial.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteHistorialClinicoAnimal.rdlc";
            reportViewerHistorial.LocalReport.DataSources.Add(new ReportDataSource("ConfiguracionEmpresa", (DataTable)dtConfiguracion));
            reportViewerHistorial.LocalReport.SetParameters(parametros);
            reportViewerHistorial.LocalReport.DataSources.Add(rds);
            reportViewerHistorial.RefreshReport();
            this.reportViewerHistorial.RefreshReport();
        }
    }
}
