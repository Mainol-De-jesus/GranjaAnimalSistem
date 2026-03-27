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
    public partial class FormReporteAnimalesTratados : Form
    {
        public FormReporteAnimalesTratados()
        {
            InitializeComponent();
        }

        private void FormReporteAnimalesTratados_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
            CargarReporte();
        }

        public void CargarReporte()
        {
            // Llamar al método de tu BLL
            List<AnimalesTratadosDTO> lista = AplicarTratamientoBLL.ObtenerAnimalesTratados();

            // Crear DataTable del DataSet tipado
            var dt = new DsAnimalesTratados.AnimalesTratadosDTDataTable();

            foreach (var item in lista)
            {
                dt.Rows.Add(
                    item.TratamientoID,
                    item.AnimalID,
                    item.Animal,
                    item.Enfermedad,
                    item.TipoTratamiento,
                    item.Medicamento,
                    item.DosisAplicada,
                    item.Medida,
                    item.FechaAplicacion,
                    item.FechaRegistro,
                    item.UsuarioID
                );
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

            var dtConfiguracion = new DsAnimalesTratados.ConfiguracionEmpresaDataTable();

            var rowConfig = dtConfiguracion.NewConfiguracionEmpresaRow();
            rowConfig.Logo = logoBytes != null ? logoBytes : new byte[0];
            dtConfiguracion.Rows.Add(rowConfig);
       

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
            ReportDataSource rdsLogo = new ReportDataSource("ConfiguracionEmpresa", (DataTable)dtConfiguracion);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DsAnimalesTratados", (System.Data.DataTable)dt));
            reportViewer1.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteAnimalesTratados.rdlc";
            reportViewer1.LocalReport.DataSources.Add(rdsLogo);

            // Asignar los parámetros al Reporte
            reportViewer1.LocalReport.SetParameters(parametros);
            reportViewer1.RefreshReport();
        }
    }
}
