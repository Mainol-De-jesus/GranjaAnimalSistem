using BLL;
using DALL.Models;
using iTextSharp.text.xml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FormSalidaAnimal: Form
    {
        public int UsuarioActualID { get; set; }
        private int asignacionAnimalID; 
        private int animalID;

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public FormSalidaAnimal (int UsuarioID, int animalId)
        {
            InitializeComponent();
            UsuarioActualID = UsuarioID;
            this.animalID = animalId;

            // Mostrar el ID en el textbox
           txtAnimalID.Text = animalID.ToString();
           txtAnimalID.Enabled = true; // Opcional: evitar que se modifique manualmente

           CargarEstabloDelAnimal();
        }

        private void FormSalidaAnimal_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }


        private void CargarEstabloDelAnimal()
        {
            try
            {
                var asignacion = db.AsignacionEstabloAnimal
                    .FirstOrDefault(a => a.AnimalID == animalID);

                if (asignacion != null && asignacion.Establo != null)
                {
                    textBoxEstablo.Text = asignacion.Establo.NombreEstablo;
                    asignacionAnimalID = asignacion.AsignacionAnimalID; // ← Guarda el ID aquí
                }
                else
                {
                    textBoxEstablo.Text = "Sin asignar";
                    asignacionAnimalID = 0; // ← Manejo de caso sin asignación
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el establo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        public void CargarDatos()
        {
            try
            {

                comboBoxMotivo.Items.Clear(); // Limpiar cualquier dato previo

                comboBoxMotivo.Items.Add("Venta");
                comboBoxMotivo.Items.Add("Muerte natural");
                comboBoxMotivo.Items.Add("Enfermedad");
                comboBoxMotivo.Items.Add("Robo o pérdida");
                comboBoxMotivo.Items.Add("Sacrificio sanitario");
                comboBoxMotivo.Items.Add("Transferencia a otra granja");
                comboBoxMotivo.Items.Add("Uso para reproducción");
                comboBoxMotivo.DropDownStyle = ComboBoxStyle.DropDownList; // Evita que el usuario escriba manualmente


                /* comboBoxCualquiera.DropDownStyle = ComboBoxStyle.DropDownList;*/ // Evita que el usuario escriba manualmente
            }
            catch (Exception e)
            {
                MessageBox.Show("Ha ocurrido un error" + e.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                SalidaAnimal oSalida = new SalidaAnimal();

                DialogResult result = MessageBox.Show("¿Está seguro que desea registrar la salida de este animal? Esta acción también lo eliminará del sistema.",
                                             "Confirmación",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                // Verifica si es una nueva salida
                if (string.IsNullOrEmpty(textBoxSalidaID.Text))
                {
                    // Validación: asegurarse de que el animal tenga un establo asignado
                    if (asignacionAnimalID == 0)
                    {
                        MessageBox.Show("Este animal no tiene una asignación de establo válida.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Cancela el guardado
                    }
                    // Corrige la conversión del valor
                    oSalida.AnimalID = Convert.ToInt32(txtAnimalID.Text);
                    oSalida.AsignacionAnimalID = asignacionAnimalID; // ← USAR ID REAL                                                                     // Asegúrate que este contiene el ID correcto
                    oSalida.UsuarioID = UsuarioActualID;
                    oSalida.Motivo = comboBoxMotivo.SelectedItem?.ToString();
                    oSalida.FechaRegistroSalida = DateTime.Now;
                    oSalida.FechaCaso = DateTimePickerFechaCaso.Value;
                    oSalida.Observaciones = textBoxObservaciones.Text;

                  
                    // REGISTRAR SALIDA
                    SalidaAnimalBLL.CrearSalida(oSalida);

                    // CAMBIAR ESTADO DE LA ASIGNACIÓN A INACTIVO
                    var asignacion = db.AsignacionEstabloAnimal
                                       .FirstOrDefault(a => a.AsignacionAnimalID == oSalida.AsignacionAnimalID && a.Estado == "Activo");

                    if (asignacion != null)
                    {
                        asignacion.Estado = "Inactivo";

                        // DISMINUIR CANTIDAD EN EL ESTABLO
                        var establo = db.Establo.FirstOrDefault(d => d.EstabloID == asignacion.EstabloID);
                        if (establo != null && establo.CantidadActual > 0)
                        {
                            establo.CantidadActual -= 1;
                        }

                        db.SaveChanges();
                    }

                    // También podrías eliminar el animal si es necesario
                    AnimalBLL.DarSalidaAnimal(oSalida.AnimalID.Value);

                    MessageBox.Show("Salida registrada y animal removido correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    // ACTUALIZAR SALIDA EXISTENTE
                    oSalida.SalidaID = Convert.ToInt32(textBoxSalidaID.Text);
                    oSalida.AnimalID = Convert.ToInt32(txtAnimalID.Text);
                    oSalida.AsignacionAnimalID = asignacionAnimalID; // ← USAR ID REAL
                    oSalida.UsuarioID = UsuarioActualID;
                    oSalida.Motivo = comboBoxMotivo.SelectedItem?.ToString();
                    oSalida.FechaRegistroSalida = DateTime.Now;
                    oSalida.FechaCaso = DateTimePickerFechaCaso.Value;
                    oSalida.Observaciones = textBoxObservaciones.Text;

                    SalidaAnimalBLL.ActualizarSalida(oSalida);
                }

                MessageBox.Show("Registro guardado correctamente.");
                this.Close();
                CargarDatos();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                string errores = "";
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        errores += $"Propiedad: {validationError.PropertyName} - Error: {validationError.ErrorMessage}\n";
                    }
                }
                MessageBox.Show(errores, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
