using BLL;
using DALL;
using DALL.Models;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReportesApp
{
    public partial class FormDiagnosticosPorPeriodo : Form
    {
        public FormDiagnosticosPorPeriodo()
        {
            InitializeComponent();
        }

        private void FormDiagnosticosPorPeriodo_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public void CargarReporte()
        {
            using (var db = new GestionAnimalesDBEntities())
            {
                // 1. Rango de fechas
                DateTime fechaInicio = dtpDesde.Value.Date;
                DateTime fechaFin = dtpHasta.Value.Date.AddDays(1).AddTicks(-1); // Incluye todo el día

                // 2. Consulta de diagnósticos
                var datos = db.DiagnosticoAnimal
                    .Include(d => d.Animal.Especie)
                    .Include(d => d.Animal.Raza)
                    .Include(d => d.Usuarios)
                    .Include(d => d.CondicionAnimal)
                    .Include(d => d.DetalleDiagnosticoAnimal.Select(dd => dd.Enfermedades))
                    .Include(d => d.DetalleDiagnosticoAnimal.Select(dd => dd.TipoDiagnostico))
                    .Where(d => d.FechaDiagnostico >= fechaInicio && d.FechaDiagnostico <= fechaFin)
                    .SelectMany(d => d.DetalleDiagnosticoAnimal.Select(dd => new
                    {
                        FechaDiagnostico = d.FechaDiagnostico,
                        Especie = d.Animal.Especie.NombreEspecie,
                        Raza = d.Animal.Raza.NombreRaza,
                        AnimalID = d.Animal.AnimalID,
                        NombreAnimal = d.Animal.NombreAnimal,
                        TipoDiagnostico = dd.TipoDiagnostico != null ? dd.TipoDiagnostico.Nombre : "No especificado",
                        CondicionAnimal = d.CondicionAnimal.TipoCondicion,
                        EnfermedadDetectada = dd.Enfermedades.NombreEnfermedad,
                        UsuarioDiagnostico = d.Usuarios.NombreUsuario,
                        DescripcionDetalle = dd.DescripcionDetalle
                    }))
                    .ToList();

                // 3. Datos institucionales
                string nombreEmpresa = ConfiguracionBLL.ObtenerNombreEmpresa();
                string direccion = ConfiguracionBLL.ObtenerDireccion();
                string contacto = ConfiguracionBLL.ObtenerContacto();
                string rnc = ConfiguracionBLL.ObtenerRNC();
                string fechaEmision = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                string usuarioEmisor = SesionActual.UsuarioActual?.NombreUsuario ?? "Usuario no identificado";
                string pieDePagina = $"© {DateTime.Now.Year} {nombreEmpresa}. Todos los derechos reservados.";

                // 4. Logo institucional
                byte[] logoBytes = ConfiguracionDAL.ObtenerLogo();
                var dtConfiguracion = new DsDiagnosticosPorFechas.ConfiguracionEmpresaDataTableDataTable();
                var rowConfig = dtConfiguracion.NewConfiguracionEmpresaDataTableRow();
                rowConfig.Logo = logoBytes ?? new byte[0];
                dtConfiguracion.Rows.Add(rowConfig);

                // 5. Parámetros del RDLC
                ReportParameter[] parametros = new ReportParameter[]
                {
                    new ReportParameter("NombreEmpresa", nombreEmpresa),
                    new ReportParameter("DireccionEmpresa", direccion),
                    new ReportParameter("ContactoEmpresa", contacto),
                    new ReportParameter("RNCEmpresa", rnc),
                    new ReportParameter("FechaEmision", fechaEmision),
                    new ReportParameter("UsuarioEmisor", usuarioEmisor),
                    new ReportParameter("PieDePagina", pieDePagina),
                    new ReportParameter("FechaInicio", fechaInicio.ToString("dd/MM/yyyy")),
                    new ReportParameter("FechaFin", fechaFin.ToString("dd/MM/yyyy"))
                };

                // 6. Cargar el RDLC
                reportViewer1.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteDiagnosticosPorFechas.rdlc";
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DiagnosticosPorFechas", datos));
                reportViewer1.LocalReport.DataSources.Add(  new ReportDataSource("ConfiguracionEmpresa", (DataTable)dtConfiguracion));
                reportViewer1.LocalReport.SetParameters(parametros);
                reportViewer1.RefreshReport();
            }
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            CargarReporte();
        }
    }

}
