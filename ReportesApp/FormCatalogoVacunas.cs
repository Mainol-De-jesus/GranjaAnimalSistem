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
    public partial class FormCatalogoVacunas : Form
    {
        public FormCatalogoVacunas()
        {
            InitializeComponent();
        }
       
        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormCatalogoVacunas_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
            CargarCatalogoVacunas();
        }


        private void CargarCatalogoVacunas()
        {
            try
            {
                // Obtener datos de vacunas
                var vacunas = (from v in db.Vacuna
                               join e in db.Especie on v.EspecieID equals e.EspecieID
                               join enf in db.Enfermedades on v.EnfermedadID equals enf.EnfermedadID
                               join u in db.Usuarios on v.UsuarioID equals u.UsuarioID
                               select new
                               {
                                   v.VacunaID,
                                   v.NombreVacuna,
                                   v.Descripcion,
                                   NombreEnfermedad = enf.NombreEnfermedad,
                                   NombreEspecie = e.NombreEspecie,
                                   NombreUsuario = u.NombreUsuario,
                                   v.FechaRegistro
                               }).ToList();

                // Convertir a DataTable tipado
                var dtVacunas = new DsCatalogoVacunas.VacunasDataTable();
                foreach (var v in vacunas)
                {
                    var row = dtVacunas.NewVacunasRow();
                    row.VacunaID = v.VacunaID;
                    row.NombreVacuna = v.NombreVacuna;
                    row.Descripcion = v.Descripcion;
                    row.NombreEnfermedad = v.NombreEnfermedad;
                    row.NombreEspecie = v.NombreEspecie;
                    row.NombreUsuario = v.NombreUsuario;
                    row.FechaRegistro = v.FechaRegistro;
                    dtVacunas.Rows.Add(row);
                }

                // Obtener detalles técnicos
                var detalles = (from dv in db.DetalleVacuna
                                join v in db.Vacuna on dv.VacunaID equals v.VacunaID
                                select new
                                {
                                    v.NombreVacuna,
                                    dv.Dosis,
                                    dv.Medida,
                                    dv.FrecuenciaIntervalo,
                                    dv.FrecuenciaUnidad,
                                    dv.NumeroDosis,
                                    dv.EdadMinimaMeses,
                                    dv.EdadMaximaMeses,
                                    dv.ViaAdministracion
                                }).ToList();

                // Convertir a DataTable tipado
                var dtDetalles = new DsCatalogoVacunas.DetallesVacunaDataTable();
                foreach (var d in detalles)
                {
                    var row = dtDetalles.NewDetallesVacunaRow();
                    row.NombreVacuna = d.NombreVacuna;
                    row.Dosis = d.Dosis;
                    row.Medida = d.Medida;
                    row.FrecuenciaIntervalo = d.FrecuenciaIntervalo;
                    row.FrecuenciaUnidad = d.FrecuenciaUnidad;
                    row.NumeroDosis = d.NumeroDosis ?? 0;
                    row.EdadMinimaMeses = d.EdadMinimaMeses ?? 0;
                    row.EdadMaximaMeses = d.EdadMaximaMeses ?? 0;
                    row.ViaAdministracion = d.ViaAdministracion;
                    dtDetalles.Rows.Add(row);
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
                reportViewer1.LocalReport.ReportEmbeddedResource = "ReportesApp.Reportes.ReporteCatalogoVacunas.rdlc";

                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("Vacunas", (DataTable)dtVacunas));
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DetallesVacuna", (DataTable)dtDetalles));
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("ConfiguracionEmpresa", (DataTable)dtConfiguracion));
                reportViewer1.LocalReport.SetParameters(parametros);
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el catálogo: " + ex.Message);
            }
        }
    }
}
