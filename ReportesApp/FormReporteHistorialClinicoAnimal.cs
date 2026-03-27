using BLL;
using DALL;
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
using BLL.DTOS;


namespace ReportesApp
{
    public partial class FormReporteHistorialClinicoAnimal : Form
    {
        public FormReporteHistorialClinicoAnimal()
        {
            InitializeComponent();
        }

        private int _animalId;

        public FormReporteHistorialClinicoAnimal(int animalId)
        {
            InitializeComponent();
            _animalId = animalId;
        }

        private void FormReporteHistorialClinicoAnimal_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        public void CargarReporte(HistorialClinicoDTO historial)
        {
            // Obtener historial clínico desde tu BLL
            //var historial = HistorialClinicoBLL.ObtenerHistorialClinico(_animalId);

            // Crear DataTable del DataSet tipado
            var dtHistorial = new DsHistorialClinico.HistorialClinicoDataTable();

            var row = dtHistorial.NewHistorialClinicoRow();
            row.AnimalID = historial.AnimalID;
            row.Especie = historial.Especie;
            row.Raza = historial.Raza;
            row.FechaDiagnostico = historial.FechaDiagnostico;
            row.Condicion = historial.Condicion;
            row.UsuarioDiagnostico = historial.UsuarioDiagnostico;
            row.ObservacionesDiagnostico = historial.ObservacionesDiagnostico;
            dtHistorial.Rows.Add(row);

            // Enfermedades
            var dtEnfermedades = new DsHistorialClinico.EnfermedadesDataTable();
            foreach (var enf in historial.Enfermedades)
            {
                dtEnfermedades.Rows.Add(enf.Enfermedad, enf.TipoDiagnostico, enf.DescripcionDetalle);
            }

            // Tratamiento
            var dtTratamiento = new DsHistorialClinico.TratamientoDataTable();
            if (historial.Tratamiento != null)
            {
                dtTratamiento.Rows.Add(
                    historial.Tratamiento.TipoTratamiento,
                    historial.Tratamiento.FechaInicio,
                    historial.Tratamiento.FechaFin,
                    historial.Tratamiento.Estado,
                    historial.Tratamiento.UsuarioTratamiento
                );
            }

            // Aplicaciones
            var dtAplicaciones = new DsHistorialClinico.AplicacionesDataTable();
            foreach (var app in historial.Aplicaciones)
            {
                dtAplicaciones.Rows.Add(
                    app.Medicamento,
                    app.FechaAplicacion,
                    app.DosisAplicada,
                    app.Medida,
                    app.UsuarioAplicador,
                    app.Observaciones
                );
            }

            // Evolución
            var dtEvolucion = new DsHistorialClinico.EvolucionDataTable();
            if (historial.Evolucion != null)
            {
                dtEvolucion.Rows.Add(
                    historial.Evolucion.Estado,
                    historial.Evolucion.FechaInicio,
                    historial.Evolucion.FechaRecuperacion,
                    historial.Evolucion.Observaciones
                );
            }

            // Datos de la empresa
            string nombreEmpresa = ConfiguracionBLL.ObtenerNombreEmpresa();
            string direccion = ConfiguracionBLL.ObtenerDireccion();
            string contacto = ConfiguracionBLL.ObtenerContacto();
            string rnc = ConfiguracionBLL.ObtenerRNC();
            string fechaEmision = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            string usuarioEmisor = SesionActual.UsuarioActual?.NombreUsuario ?? "Usuario no identificado";
            string pieDePagina = $"© {DateTime.Now.Year} {nombreEmpresa}. Todos los derechos reservados.";

            byte[] logoBytes = ConfiguracionDAL.ObtenerLogo();
            var dtConfiguracion = new DsHistorialClinico.ConfiguracionEmpresaDataTable();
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

            // Cargar los DataSources
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DsHistorialClinico", (object)dtHistorial));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("Enfermedades", (object)dtEnfermedades));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("Tratamiento", (object)dtTratamiento));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("Aplicaciones", (object)dtAplicaciones));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("Evolucion", (object)dtEvolucion));
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("ConfiguracionEmpresa", (object)dtConfiguracion));

            reportViewer1.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteHistorialClinicoAnimalCompleto.rdlc";
            reportViewer1.LocalReport.SetParameters(parametros);
            reportViewer1.RefreshReport();
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtAnimalID.Text.Trim(), out int animalId) && animalId > 0)
            {
                var historial = HistorialClinicoBLL.ObtenerHistorialClinico(animalId);

                if (historial == null)
                {
                    MessageBox.Show("No se encontró historial clínico para el ID ingresado.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CargarReporte(historial);
            }
            else
            {
                MessageBox.Show("Ingrese un ID válido.", "Entrada inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtAnimalID_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo dígitos y teclas de control (como backspace)
            e.Handled = !(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar) || char.IsWhiteSpace(e.KeyChar));

        }
    }
}
