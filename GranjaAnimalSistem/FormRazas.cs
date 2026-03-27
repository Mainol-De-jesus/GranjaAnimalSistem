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

namespace GranjaAnimalSistem
{
    public partial class FormRazas: Form
    {

        public FormRazas()
        {
            InitializeComponent();
        }


        private void FormRazas_Load(object sender, EventArgs e)
        {
            CargarDatos();
            DiseñarTabla();
        }

        public void CargarDatos()
        {
            using (GestionAnimalesDBEntities db = new GestionAnimalesDBEntities())
            {
                dataGridViewRazas.DataSource = RazaBLL.GetAllRazasDataGrid();
                var especies = EspecieBLL.GetAllEspeciesForComboBox()
                    .Select(e => new { e.EspecieID, e.NombreEspecie })
                    .ToList();

                especies.Insert(0, new { EspecieID = 0, NombreEspecie = "----Seleccionar----" });

                comboBoxEspecie.DisplayMember = "NombreEspecie";
                comboBoxEspecie.ValueMember = "EspecieID";
                comboBoxEspecie.DataSource = especies;
                comboBoxEspecie.DropDownStyle = ComboBoxStyle.DropDownList;
            }

        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textNombreRaza.Text) ||
                    string.IsNullOrWhiteSpace(textBoxDescripcionRaza.Text) ||
                    string.IsNullOrWhiteSpace(textBoxCaracteristicasRaza.Text) ||
                    comboBoxEspecie.SelectedIndex <= 0)
                {
                    MessageBox.Show("Todos los campos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Raza oRaza = new Raza
                {
                    NombreRaza = textNombreRaza.Text.Trim(),
                    Descripcion = textBoxDescripcionRaza.Text.Trim(),
                    Caracteristicas = textBoxCaracteristicasRaza.Text.Trim(),
                    EspecieID = Convert.ToInt16(comboBoxEspecie.SelectedValue)
                };

                RazaBLL.CrearRaza(oRaza);
                MessageBox.Show("Registro guardado correctamente");
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ha ocurrido un error al momento de registrar la raza:\n" + ex.Message, "Mensaje de error");
            }
        }

        private void dataGridViewRazas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewRazas.CurrentRow != null)
            {
                // Para cada celda, verificamos si el valor es nulo antes de intentar convertirlo a string.
                // Si es nulo, asignamos una cadena vacía ("") en su lugar.
                textRazaID.Text = dataGridViewRazas.CurrentRow.Cells["RazaID"].Value?.ToString() ?? string.Empty;
                textNombreRaza.Text = dataGridViewRazas.CurrentRow.Cells["NombreRaza"].Value?.ToString() ?? string.Empty;
                textBoxDescripcionRaza.Text = dataGridViewRazas.CurrentRow.Cells["Descripcion"].Value?.ToString() ?? string.Empty;
                textBoxCaracteristicasRaza.Text = dataGridViewRazas.CurrentRow.Cells["Caracteristicas"].Value?.ToString() ?? string.Empty;
                comboBoxEspecie.Text = dataGridViewRazas.CurrentRow.Cells["NombreEspecie"].Value?.ToString() ?? string.Empty;
            }
        }

        public void DiseñarTabla()
        {
            dataGridViewRazas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(213, 218, 223);
        }


        // Método para limpiar todos los campos del formulario
        private void LimpiarCampos()
        {
            textRazaID.Text = string.Empty;
            textNombreRaza.Text = string.Empty;
            textBoxDescripcionRaza.Text = string.Empty;
            textBoxCaracteristicasRaza.Text = string.Empty;

            // 2. Seleccionar el primer elemento de la lista (siempre y cuando haya elementos).
            if (comboBoxEspecie.Items.Count > 0)
            {
                comboBoxEspecie.SelectedIndex = 0;
            }
            else
            {
                // Si no hay elementos, simplemente limpia el texto si se pudiera escribir manualmente
                comboBoxEspecie.Text = string.Empty;
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textRazaID.Text))
                {
                    MessageBox.Show("Debe seleccionar una raza para actualizar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textNombreRaza.Text) ||
                    string.IsNullOrWhiteSpace(textBoxDescripcionRaza.Text) ||
                    string.IsNullOrWhiteSpace(textBoxCaracteristicasRaza.Text) ||
                    comboBoxEspecie.SelectedIndex <= 0)
                {
                    MessageBox.Show("Todos los campos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Raza oRaza = new Raza
                {
                    RazaID = Convert.ToInt32(textRazaID.Text),
                    NombreRaza = textNombreRaza.Text.Trim(),
                    Descripcion = textBoxDescripcionRaza.Text.Trim(),
                    Caracteristicas = textBoxCaracteristicasRaza.Text.Trim(),
                    EspecieID = Convert.ToInt16(comboBoxEspecie.SelectedValue)
                };

                RazaBLL.ActualizarRaza(oRaza);
                MessageBox.Show("Registro actualizado correctamente");
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ha ocurrido un error al momento de actualizar:\n" + ex.Message, "Mensaje de error");
            }
        }

        private void textNombreRaza_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void textBoxDescripcionRaza_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBoxCaracteristicasRaza_KeyPress(object sender, KeyPressEventArgs e)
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
