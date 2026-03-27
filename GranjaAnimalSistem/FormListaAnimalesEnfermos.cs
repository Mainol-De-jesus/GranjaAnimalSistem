using DALL.Models;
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
    public partial class FormListaAnimalesEnfermos : Form
    {
        public int UsuarioActualID {  get; set; }

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public FormListaAnimalesEnfermos(int usuarioActualID)
        {
            InitializeComponent();
            CargarAnimalesEnfermosActivos();
            UsuarioActualID = usuarioActualID;
        }

        private void FormListaAnimalesEnfermos_Load(object sender, EventArgs e)
        {

        }


        private void CargarAnimalesEnfermosActivos()
        {
            try
            {
                var lista = db.AnimalesEnfermos
                    .Where(ae => ae.Estado == "Activo")
                    .SelectMany(ae => ae.DiagnosticoAnimal.DetalleDiagnosticoAnimal.Select(dd => new
                    {
                        ae.EnfermoID,
                        ae.AnimalID,
                        NombreAnimal = ae.Animal.NombreAnimal,
                        ae.DiagnosticoID,
                        Enfermedad = dd.Enfermedades.NombreEnfermedad, // Una fila por enfermedad
                        Condicion = ae.DiagnosticoAnimal.CondicionAnimal.TipoCondicion,
                        CondicionID = ae.DiagnosticoAnimal.CondicionID,
                        ae.FechaInicio,
                        ae.Estado,
                        ae.Observaciones
                    }))
                    .ToList();

                dgvAnimalesEnfermos.DataSource = lista;

                dgvAnimalesEnfermos.Columns["EnfermoID"].Visible = false;
                dgvAnimalesEnfermos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista de animales enfermos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCrearTratamiento_Click(object sender, EventArgs e)
        {
            // Verificar que hay una fila seleccionada en dgvAnimalesEnfermos y que contiene los datos necesarios
            if (dgvAnimalesEnfermos.CurrentRow != null &&
                dgvAnimalesEnfermos.CurrentRow.Cells["DiagnosticoID"].Value != null &&
                dgvAnimalesEnfermos.CurrentRow.Cells["AnimalID"].Value != null)
            {
                int diagnosticoID = Convert.ToInt32(dgvAnimalesEnfermos.CurrentRow.Cells["DiagnosticoID"].Value);
                int animalID = Convert.ToInt32(dgvAnimalesEnfermos.CurrentRow.Cells["AnimalID"].Value);
                int condicionID = Convert.ToInt32(dgvAnimalesEnfermos.CurrentRow.Cells["CondicionID"].Value);

                // Crear instancia del formulario de tratamiento pasando los valores necesarios
                FormAgregarTratamientos formularioTratamiento = new FormAgregarTratamientos(UsuarioActualID, animalID, diagnosticoID, condicionID)
                {
                    TopLevel = false,
                    Dock = DockStyle.Fill
                };

                // Obtener la instancia del formulario principal
                FormularioPrincipal formularioPrincipal = Application.OpenForms.OfType<FormularioPrincipal>().FirstOrDefault();

                if (formularioPrincipal != null)
                {
                    formularioPrincipal.PanelCentral.Controls.Clear();
                    formularioPrincipal.PanelCentral.Controls.Add(formularioTratamiento);
                    formularioTratamiento.Show();
                }
                else
                {
                    MessageBox.Show("No se pudo encontrar el formulario principal.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un animal enfermo válido para registrar un tratamiento.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
