using DALL.Models;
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

namespace GranjaAnimalSistem
{
    public partial class EstadoSaludForm : Form
    {
        private List<int> animalIDs;
        private GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public EstadoSaludForm(List<int> animalIDs)
        {
            InitializeComponent();
            this.animalIDs = animalIDs;
        }

        private void EstadoSaludForm_Load(object sender, EventArgs e)
        {
            CargarEstadoSaludAnimales();
        }

        private void CargarEstadoSaludAnimales()
        {
            var estados = (from estado in db.EstadoSaludAnimal
                           join animal in db.Animal on estado.AnimalID equals animal.AnimalID
                           join condicion in db.CondicionAnimal on estado.CondicionID equals condicion.CondicionID
                           join diagnostico in db.DiagnosticoAnimal on estado.DiagnosticoID equals diagnostico.DiagnosticoID into diagLeft
                           from diagnostico in diagLeft.DefaultIfEmpty()
                           join tratamiento in db.Tratamiento on estado.TratamientoID equals tratamiento.TratamientoID into tratLeft
                           from tratamiento in tratLeft.DefaultIfEmpty()
                           join vacuna in db.Vacuna on estado.VacunaID equals vacuna.VacunaID into vacunaLeft
                           from vacuna in vacunaLeft.DefaultIfEmpty()
                           where animalIDs.Contains(estado.AnimalID)
                           select new
                           {
                               estado,
                               animal,
                               condicion,
                               diagnostico,
                               tratamiento,
                               vacuna
                           })
                   .AsEnumerable() // ← Cambiar a LINQ to Objects aquí
                   .SelectMany(e => e.diagnostico != null && e.diagnostico.DetalleDiagnosticoAnimal.Any()
                        ? e.diagnostico.DetalleDiagnosticoAnimal.Select(detalle => new
                        {
                            e.estado.EstadoSaludID,
                            e.estado.AnimalID,
                            Condicion = e.condicion.TipoCondicion,
                            e.estado.FechaEstado,
                            e.estado.Observaciones,
                            Diagnostico = detalle.Enfermedades.NombreEnfermedad, // Cada enfermedad en fila
                            Tratamiento = e.tratamiento != null ? e.tratamiento.TipoTratamiento.Nombre : "",
                            Vacuna = e.vacuna != null ? e.vacuna.NombreVacuna : ""
                        })
                        : new[] {
                            new {
                                e.estado.EstadoSaludID,
                                e.estado.AnimalID,
                                Condicion = e.condicion.TipoCondicion,
                                e.estado.FechaEstado,
                                e.estado.Observaciones,
                                Diagnostico = "", // No hay detalles
                                Tratamiento = e.tratamiento != null ? e.tratamiento.TipoTratamiento.Nombre : "",
                                Vacuna = e.vacuna != null ? e.vacuna.NombreVacuna : ""
                            }
                        })
                   .ToList();

            dgvEstadoSalud.DataSource = estados;
        }
    }
}
