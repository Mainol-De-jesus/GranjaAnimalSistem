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
    public partial class FormActualizarEstadoSalud : Form
    {
        private int AnimalID;
        private GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public FormActualizarEstadoSalud(int animalID)
        {
            InitializeComponent();
            AnimalID = animalID;
        }

        private void FormActualizarEstadoSalud_Load(object sender, EventArgs e)
        {
            CargarCondicionesAnimal();
        }

        private void CargarCondicionesAnimal()
        {
            var condiciones = db.CondicionAnimal.ToList();

            cmbCondicion.DataSource = condiciones;
            cmbCondicion.DisplayMember = "TipoCondicion"; // <-- Ajusta al nombre real del campo en tu tabla
            cmbCondicion.ValueMember = "CondicionID"; // <-- Ajusta al nombre de la PK de la tabla
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbCondicion.SelectedValue == null)
            {
                MessageBox.Show("Seleccione una condición válida.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int condicionAnimalID = Convert.ToInt32(cmbCondicion.SelectedValue);
            string observaciones = txtObservaciones.Text;

            var estadoSalud = db.EstadoSaludAnimal.FirstOrDefault(s => s.AnimalID == AnimalID);

            if (estadoSalud != null)
            {
                estadoSalud.CondicionID = condicionAnimalID;
                estadoSalud.Observaciones = observaciones;
                estadoSalud.FechaEstado = DateTime.Now;

                db.SaveChanges();

                MessageBox.Show("Estado de salud actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("No se encontró Estado de Salud para este animal.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
