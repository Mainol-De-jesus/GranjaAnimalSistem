using BLL;
using DALL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Validation;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FormAgregarDiagnostico : Form
    {

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public int UsuarioActualID { get; set; }
        private int asignacionAnimalID;
        private int animalID;

        private DiagnosticoAnimal nuevoDiagnostico;
        private List<DetalleDiagnosticoAnimal> detallesDiagnostico = new List<DetalleDiagnosticoAnimal>();
        private List<DetalleDiagnosticoAnimal> listaDetalles = new List<DetalleDiagnosticoAnimal>();


        public FormAgregarDiagnostico(int UsuarioID, int animalId)
        {
            InitializeComponent();
            UsuarioActualID = UsuarioID;
            this.animalID = animalId;
           
            txtAnimalID.Text = animalID.ToString();
            txtAnimalID.Enabled = true;
            CargarEstabloDelAnimal();
            CargarDatos();
        }


        public void CargarDatos() {
            comboBoxCondicion.DataSource = db.CondicionAnimal.ToList();
            comboBoxCondicion.DisplayMember = "TipoCondicion";
            comboBoxCondicion.ValueMember = "CondicionID";
            comboBoxCondicion.SelectedIndex = -1;

            comboBoxEnfermedad.DataSource = db.Enfermedades.ToList();
            comboBoxEnfermedad.DisplayMember = "NombreEnfermedad";
            comboBoxEnfermedad.ValueMember = "EnfermedadID";
            comboBoxEnfermedad.SelectedIndex = -1;

            comboBoxTipoDiagnostico.DataSource = db.TipoDiagnostico.ToList();
            comboBoxTipoDiagnostico.DisplayMember = "Nombre";
            comboBoxTipoDiagnostico.ValueMember = "TipoDiagnosticoID";
            comboBoxTipoDiagnostico.SelectedIndex = -1;
        }


        private void CargarEstabloDelAnimal()
        {
            try
            {
                var asignacion = db.AsignacionEstabloAnimal
                    .FirstOrDefault(a => a.AnimalID == animalID);

                if (asignacion != null && asignacion.Establo != null)
                {
                    txtEstabloID.Text = asignacion.Establo.NombreEstablo;
                    asignacionAnimalID = asignacion.AsignacionAnimalID; // ← Guarda el ID aquí
                }
                else
                {
                    txtEstabloID.Text = "Sin asignar";
                    asignacionAnimalID = 0; // ← Manejo de caso sin asignación
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el establo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // VALIDACIÓN DE CAMPOS GENERALES DEL DIAGNÓSTICO
            if (comboBoxCondicion.SelectedValue == null || string.IsNullOrWhiteSpace(textBoxDescripcion.Text))
            {
                MessageBox.Show("Debe completar todos los campos generales del diagnóstico.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // VALIDACIÓN DE DETALLES
            if (listaDetalles.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un detalle (Enfermedad y Tipo de Diagnóstico) al diagnóstico.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // CONFIRMACIÓN DEL USUARIO
            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro que desea guardar este diagnóstico y sus detalles?",
                "Confirmar Guardado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.No)
            {
                return; // Cancelar si el usuario dice No
            }

            try
            {
                // CREAR DIAGNÓSTICO
                var nuevoDiagnostico = new DiagnosticoAnimal
                {
                    AnimalID = animalID,
                    AsignacionAnimalID = asignacionAnimalID,
                    UsuarioID = UsuarioActualID,
                    CondicionID = Convert.ToInt32(comboBoxCondicion.SelectedValue),
                    Descripcion = textBoxDescripcion.Text.Trim(),
                    FechaDiagnostico = DateTime.Now
                };

                db.DiagnosticoAnimal.Add(nuevoDiagnostico);
                db.SaveChanges();  // ← Aquí se genera el DiagnosticoID

                // ASOCIAR DETALLES AL DIAGNÓSTICO
                foreach (var detalle in listaDetalles)
                {
                    detalle.DiagnosticoID = nuevoDiagnostico.DiagnosticoID;
                    db.DetalleDiagnosticoAnimal.Add(detalle);
                }

                db.SaveChanges();


                // Registro en AnimalesEnfermos
                AnimalesEnfermos nuevoEnfermo = new AnimalesEnfermos
                {
                    AnimalID = nuevoDiagnostico.AnimalID,
                    DiagnosticoID = nuevoDiagnostico.DiagnosticoID,
                    FechaInicio = DateTime.Now,
                    Estado = "Activo",
                    Observaciones = textBoxDescripcion.Text
                };
                db.AnimalesEnfermos.Add(nuevoEnfermo);

                // Estado Salud Animal
                EstadoSaludAnimal nuevoEstado = new EstadoSaludAnimal
                {
                    AnimalID = nuevoDiagnostico.AnimalID,
                    DiagnosticoID = nuevoDiagnostico.DiagnosticoID,
                    CondicionID = nuevoDiagnostico.CondicionID,
                    FechaEstado = DateTime.Now,
                    Observaciones = textBoxDescripcion.Text,
                    UsuarioID = UsuarioActualID
                };
                db.EstadoSaludAnimal.Add(nuevoEstado);

                db.SaveChanges();

                MessageBox.Show("Diagnóstico y detalles guardados correctamente.");
                LimpiarCampos();
                detallesDiagnostico.Clear();
                dataGridViewDetalles.DataSource = null;

            }
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error al guardar el diagnóstico: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            //}
            catch (DbEntityValidationException ex)
            {
                foreach (var eve in ex.EntityValidationErrors)
                {
                    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage);
                    }
                }
                throw;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.InnerException?.InnerException?.Message ?? ex.Message);
            }



        }

        private void LimpiarCampos()
        {
            txtAnimalID.Clear();
            txtEstabloID.Clear();
            comboBoxCondicion.SelectedIndex = -1;
            comboBoxEnfermedad.SelectedIndex = -1;
            comboBoxTipoDiagnostico.SelectedIndex = -1;
            textBoxDescripcion.Clear();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Preguntar si realmente desea cancelar
            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro que desea cancelar la creacion del diagnostico?",
                "Cancelar Operación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.Yes)
            {
                this.Close();  // Cierra el formulario
            }
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (comboBoxEnfermedad.SelectedValue == null || comboBoxTipoDiagnostico.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar una Enfermedad y un Tipo de Diagnóstico.");
                return;
            }

            var detalle = new DetalleDiagnosticoAnimal
            {
                EnfermedadID = Convert.ToInt32(comboBoxEnfermedad.SelectedValue),
                TipoDiagnosticoID = Convert.ToInt32(comboBoxTipoDiagnostico.SelectedValue),
                DescripcionDetalle = textBoxObservacionesDetalle.Text,
            };

            listaDetalles.Add(detalle);

            // Refrescar DataGridView con la lista
            dataGridViewDetalles.DataSource = null;
            dataGridViewDetalles.DataSource = listaDetalles.Select(d => new
            {
                Enfermedad = db.Enfermedades.FirstOrDefault(a => a.EnfermedadID == d.EnfermedadID)?.NombreEnfermedad,
                TipoDiagnostico = db.TipoDiagnostico.FirstOrDefault(td => td.TipoDiagnosticoID == d.TipoDiagnosticoID)?.Nombre,
                d.DescripcionDetalle
            }).ToList();

            // Limpiar campos
            comboBoxEnfermedad.SelectedIndex = -1;
            comboBoxTipoDiagnostico.SelectedIndex = -1;
            textBoxObservacionesDetalle.Clear();
        }
    }
}
