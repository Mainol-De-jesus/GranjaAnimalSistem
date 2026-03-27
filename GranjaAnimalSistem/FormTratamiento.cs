using BLL;
using DALL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FormTratamiento: Form
    {
        public int UsuarioActualID { get; set; }
        public FormTratamiento(int UsuarioID)
        {
            InitializeComponent();
            UsuarioActualID = UsuarioID;
        }

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void CargarTratamientosActivos()
        {
            var tratamientosActivos = (from t in db.Tratamiento
                                       join d in db.DiagnosticoAnimal on t.DiagnosticoID equals d.DiagnosticoID
                                       join dd in db.DetalleDiagnosticoAnimal on t.DiagnosticoID equals dd.DiagnosticoID
                                       join a in db.Animal on d.AnimalID equals a.AnimalID
                                       join dt in db.DetalleTratamiento on t.TratamientoID equals dt.TratamientoID
                                       join art in db.Articulo on dt.ArticuloID equals art.ArticuloID
                                       where t.Estado.ToLower() == "activo"
                                       select new
                                       {
                                           t.TratamientoID,
                                           DetalleID = dt.DetalleTratamientoID,
                                           Diagnostico = dd.Enfermedades.NombreEnfermedad,
                                           Medicamento = art.Nombre,
                                           Dosis = dt.Dosis + " " + dt.Medida,
                                           Frecuencia = dt.FrecuenciaIntervalo + " " + dt.FrecuenciaUnidad,
                                           t.FechaInicio,
                                           t.FechaFin,
                                           t.Estado
                                       }).ToList();
            dgvTratamientosActivos.DataSource = tratamientosActivos;
            dgvTratamientosActivos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void VerificarTratamientosFinalizados()
        {
            var tratamientos = db.Tratamiento.Where(t => t.Estado == "Activo" && t.FechaFin <= DateTime.Now).ToList();

            foreach (var tratamiento in tratamientos)
            {
                tratamiento.Estado = "Finalizado";
            }

            db.SaveChanges();
            CargarTratamientosActivos(); // Refrescar el grid.
        }



        private void FormTratamiento_Load(object sender, EventArgs e)
        {
            VerificarTratamientosFinalizados();
            CargarTratamientosActivos();
        }


        private void btnAplicarTratamiento_Click(object sender, EventArgs e)
        {
            if (dgvTratamientosActivos.CurrentRow != null && dgvTratamientosActivos.CurrentRow.Cells["DetalleID"].Value != null)
            {
                int detalleID = Convert.ToInt32(dgvTratamientosActivos.CurrentRow.Cells["DetalleID"].Value);
                string dosis = dgvTratamientosActivos.CurrentRow.Cells["Dosis"].Value.ToString();

                // La Medida está incluida en la columna "Dosis" como "10 ml", lo separamos:
                string[] dosisParts = dosis.Split(' ');
                string medida = dosisParts.Length > 1 ? dosisParts[1] : "";

                FormAplicarTratamiento formAplicar = new FormAplicarTratamiento(UsuarioActualID, detalleID, dosisParts[0], medida);
                formAplicar.ShowDialog();
            }
            else
            {
                MessageBox.Show("Seleccione un tratamiento activo para aplicar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizarCondicion_Click(object sender, EventArgs e)
        {
            if (dgvTratamientosActivos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un tratamiento.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int tratamientoID = Convert.ToInt32(dgvTratamientosActivos.SelectedRows[0].Cells["TratamientoID"].Value);
            var tratamiento = db.Tratamiento.FirstOrDefault(t => t.TratamientoID == tratamientoID);

            if (tratamiento != null && tratamiento.Estado == "Finalizado")
            {
                var diagnostico = db.DiagnosticoAnimal.FirstOrDefault(d => d.DiagnosticoID == tratamiento.DiagnosticoID);
                if (diagnostico != null)
                {
                    int animalID = diagnostico.AnimalID;

                    // Abre un formulario donde actualizarás la condición
                    FormActualizarEstadoSalud form = new FormActualizarEstadoSalud(animalID);
                    form.ShowDialog();

                    // Recargas la grilla
                    CargarTratamientosActivos();
                }
            }
            else
            {
                MessageBox.Show("El tratamiento debe estar finalizado para actualizar la condición del animal.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            DateTime fechaDesde = dtpDesde.Value.Date;
            DateTime fechaHasta = dtpHasta.Value.Date;

            var tratamientosFinalizados = (from t in db.Tratamiento
                                           join d in db.DiagnosticoAnimal on t.DiagnosticoID equals d.DiagnosticoID
                                           join dd in db.DetalleDiagnosticoAnimal on t.DiagnosticoID equals dd.DetalleID
                                           join a in db.Animal on d.AnimalID equals a.AnimalID
                                           join enf in db.Enfermedades on dd.EnfermedadID equals enf.EnfermedadID
                                           join dt in db.DetalleTratamiento on t.TratamientoID equals dt.TratamientoID
                                           join art in db.Articulo on dt.ArticuloID equals art.ArticuloID
                                           where t.FechaFin >= fechaDesde && t.FechaFin <= fechaHasta
                                           select new
                                           {
                                               t.TratamientoID,
                                               a.AnimalID,
                                               Animal = a.NombreAnimal,
                                               Enfermedad = enf.NombreEnfermedad,
                                               Diagnostico = d.Descripcion,
                                               Medicamento = art.Nombre,
                                               Dosis = dt.Dosis + " " + dt.Medida,
                                               Frecuencia = dt.FrecuenciaIntervalo + " " + dt.FrecuenciaUnidad,
                                               t.FechaInicio,
                                               t.FechaFin,
                                               t.Estado
                                           }).ToList();

            dgvTratamientosActivos.DataSource = tratamientosFinalizados;
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarTratamientosActivos();
        }
    }
}
