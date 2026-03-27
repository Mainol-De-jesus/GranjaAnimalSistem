using BLL;
using DALL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace GranjaAnimalSistem
{
    public partial class FormEspecies: Form
    {

        Especie oEspecies = new Especie();
        public FormEspecies()
        {
            InitializeComponent();
        }


        private void FormEspecies_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        public void CargarDatos()
        {
            using (GestionAnimalesDBEntities db = new GestionAnimalesDBEntities())
            {
                dataGridViewEspecies.DataSource = EspecieBLL.GetAllEspeciesForGrid();
            }

        }

        private void dataGridViewEspecies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica que se haya hecho clic en una fila válida
            if (e.RowIndex >= 0)
            {
                // Obtiene la fila seleccionada
                DataGridViewRow row = dataGridViewEspecies.Rows[e.RowIndex];

                // Carga los datos de la fila en los campos del formulario
                textBoxEspecieID.Text = row.Cells["EspecieID"].Value.ToString();
                textBoxNombreEspecie.Text = row.Cells["NombreEspecie"].Value.ToString();
                textBoxHabitatEspecie.Text = row.Cells["Hábitat"].Value.ToString();
                textBoxDescripcionEspecie.Text = row.Cells["Descripcion"].Value.ToString();
            }
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(textBoxNombreEspecie.Text) ||
                    string.IsNullOrWhiteSpace(textBoxHabitatEspecie.Text) ||
                    string.IsNullOrWhiteSpace(textBoxDescripcionEspecie.Text))
                {
                    MessageBox.Show("Todos los campos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Crear objeto especie
                Especie oEspecie = new Especie
                {
                    NombreEspecie = textBoxNombreEspecie.Text.Trim(),
                    Hábitat = textBoxHabitatEspecie.Text.Trim(),
                    Descripcion = textBoxDescripcionEspecie.Text.Trim()
                };

                EspecieBLL.CrearEspecie(oEspecie);

                MessageBox.Show("Registro guardado correctamente.");
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ha ocurrido un error al momento de guardar la especie:\n" + ex.Message, "Mensaje de error");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxEspecieID.Text))
                {
                    MessageBox.Show("Debe seleccionar una especie para actualizar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxNombreEspecie.Text) ||
                    string.IsNullOrWhiteSpace(textBoxHabitatEspecie.Text) ||
                    string.IsNullOrWhiteSpace(textBoxDescripcionEspecie.Text))
                {
                    MessageBox.Show("Todos los campos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Especie oEspecie = new Especie
                {
                    EspecieID = Convert.ToInt32(textBoxEspecieID.Text),
                    NombreEspecie = textBoxNombreEspecie.Text.Trim(),
                    Hábitat = textBoxHabitatEspecie.Text.Trim(),
                    Descripcion = textBoxDescripcionEspecie.Text.Trim()
                };

                EspecieBLL.ActualizarEspecie(oEspecie);

                MessageBox.Show("Registro actualizado correctamente.");
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ha ocurrido un error al momento de actualizar la especie:\n" + ex.Message, "Mensaje de error");
            }
        }

        // Limpiar campos del formulario
        private void LimpiarCampos()
        {
            textBoxEspecieID.Clear();
            textBoxNombreEspecie.Clear();
            textBoxHabitatEspecie.Clear();
            textBoxDescripcionEspecie.Clear();
        }

        private void textBoxNombreEspecie_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void textBoxHabitatEspecie_KeyPress(object sender, KeyPressEventArgs e)
        {
                if (!char.IsControl(e.KeyChar) &&
                   !char.IsLetterOrDigit(e.KeyChar) &&
                   e.KeyChar != ' ' &&
                   e.KeyChar != '.' &&
                   e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void textBoxDescripcionEspecie_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
               !char.IsLetterOrDigit(e.KeyChar) &&
               e.KeyChar != ' ' &&
               e.KeyChar != '.' &&
               e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }
    }
}
