using BLL;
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
    public partial class FormVacuna : Form
    {
        public int UsuarioActualID {  get; set; }
        public FormVacuna(int usuarioActualID)
        {
            InitializeComponent();
            UsuarioActualID = usuarioActualID;
        }
        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormVacuna_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        public void CargarDatos()
        {

            var enfermedades = db.Enfermedades.ToList();
            enfermedades.Insert(0, new Enfermedades { EnfermedadID = 0, NombreEnfermedad = "-- Seleccione --" });
            cmbEnfermedad.DataSource = enfermedades;
            cmbEnfermedad.DisplayMember = "NombreEnfermedad";
            cmbEnfermedad.ValueMember = "EnfermedadID";
            cmbEnfermedad.SelectedIndex = 0;

            var especies = db.Especie.ToList();
            especies.Insert(0, new Especie { EspecieID = 0, NombreEspecie = "-- Seleccione --" });
            especies.Insert(1, new Especie { EspecieID = -1, NombreEspecie = "Todas las especies" });  // NUEVO
            cmbEspecie.DataSource = especies;
            cmbEspecie.DisplayMember = "NombreEspecie";
            cmbEspecie.ValueMember = "EspecieID";
            cmbEspecie.SelectedIndex = 0;

            dgvDetalles.Columns.Add("Dosis", "Dosis");
            
            // esto es para seleccionar las medidas en un combo
            DataGridViewComboBoxColumn medidaCol = new DataGridViewComboBoxColumn();
            medidaCol.Name = "Medida";
            medidaCol.HeaderText = "Medida";
            medidaCol.DataPropertyName = "Medida";
            medidaCol.Items.AddRange("ml", "cc", "g", "mg", "mlg", "oz"); 
            medidaCol.FlatStyle = FlatStyle.Flat;
            medidaCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            dgvDetalles.Columns.Add(medidaCol);

            dgvDetalles.Columns.Add("FrecuenciaIntervalo", "Intervalo");
            DataGridViewComboBoxColumn frecuenciaUnidadCol = new DataGridViewComboBoxColumn();
            frecuenciaUnidadCol.Name = "FrecuenciaUnidad";
            frecuenciaUnidadCol.HeaderText = "Unidad Frecuencia";
            frecuenciaUnidadCol.Items.AddRange("días", "horas", "semanas", "meses", "años");
            frecuenciaUnidadCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            frecuenciaUnidadCol.FlatStyle = FlatStyle.Flat;
            dgvDetalles.Columns.Add(frecuenciaUnidadCol);


            DataGridViewComboBoxColumn articuloCol = new DataGridViewComboBoxColumn();
            articuloCol.Name = "ArticuloID";
            articuloCol.HeaderText = "Medicamento (Frasco)";
            articuloCol.DataSource = db.Articulo.Where(a => a.TipoArticulo.NombreArticulo == "Vacuna").ToList();
            articuloCol.DisplayMember = "Nombre";
            articuloCol.ValueMember = "ArticuloID";
            articuloCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            articuloCol.FlatStyle = FlatStyle.Flat;
            dgvDetalles.Columns.Add(articuloCol);

            
            DataGridViewComboBoxColumn viaAdminCol = new DataGridViewComboBoxColumn();
            viaAdminCol.Name = "ViaAdministracion";
            viaAdminCol.HeaderText = "Vía de Administración";
            viaAdminCol.Items.AddRange("Oral", "Subcutánea", "Intramuscular", "Intravenosa", "Tópica", "Inhalación");
            viaAdminCol.FlatStyle = FlatStyle.Flat;
            dgvDetalles.Columns.Add(viaAdminCol);


            dgvDetalles.Columns.Add("NumeroDosis", "Número de Dosis");
            dgvDetalles.Columns.Add("EdadMinimaMeses", "Edad Mínima (meses)");
            dgvDetalles.Columns.Add("EdadMaximaMeses", "Edad Máxima (meses)");


        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones del Formulario Principal
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar el Nombre de la Vacuna.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Debe ingresar la Descripción de la Vacuna.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEnfermedad.SelectedIndex <= 0)
            {
                MessageBox.Show("Debe seleccionar una Enfermedad válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int especieID = Convert.ToInt32(cmbEspecie.SelectedValue);

            if (cmbEspecie.SelectedIndex <= 0)
            {
                MessageBox.Show("Debe seleccionar una Especie válida o 'Todas las especies'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            if (dgvDetalles.Rows.Count <= 1)
            {
                MessageBox.Show("Debe agregar al menos un detalle en la tabla.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Vacuna nuevaVacuna = new Vacuna
            {
                NombreVacuna = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text,
                EnfermedadID = Convert.ToInt32(cmbEnfermedad.SelectedValue),
                EspecieID = (especieID == -1) ? (int?)null : especieID, // NULL si es "Todas"
                UsuarioID = UsuarioActualID,
                FechaRegistro = DateTime.Now,
            };

            List<DetalleVacuna> detalles = new List<DetalleVacuna>();
            foreach (DataGridViewRow row in dgvDetalles.Rows)
            {
                if (row.IsNewRow) continue;

                // Validaciones por fila
                if (row.Cells["Dosis"].Value == null || !int.TryParse(row.Cells["Dosis"].Value.ToString(), out int dosis))
                {
                    MessageBox.Show("Debe ingresar un valor numérico en la columna 'Dosis'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (row.Cells["Medida"].Value == null)
                {
                    MessageBox.Show("Debe seleccionar una Medida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (row.Cells["FrecuenciaIntervalo"].Value == null || !int.TryParse(row.Cells["FrecuenciaIntervalo"].Value.ToString(), out int intervalo))
                {
                    MessageBox.Show("Debe ingresar un valor numérico en la columna 'Intervalo'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (row.Cells["FrecuenciaUnidad"].Value == null)
                {
                    MessageBox.Show("Debe seleccionar una Unidad de Frecuencia.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (row.Cells["ArticuloID"].Value == null)
                {
                    MessageBox.Show("Debe seleccionar un Medicamento (Frasco).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (row.Cells["ViaAdministracion"].Value == null)
                {
                    MessageBox.Show("Debe seleccionar una Vía de Administración.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? numeroDosis = null, edadMinima = null, edadMaxima = null;

                if (row.Cells["NumeroDosis"].Value != null && !string.IsNullOrEmpty(row.Cells["NumeroDosis"].Value.ToString()))
                {
                    if (int.TryParse(row.Cells["NumeroDosis"].Value.ToString(), out int tempDosis))
                        numeroDosis = tempDosis;
                    else
                    {
                        MessageBox.Show("El campo 'Número de Dosis' debe ser numérico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (row.Cells["EdadMinimaMeses"].Value != null && !string.IsNullOrEmpty(row.Cells["EdadMinimaMeses"].Value.ToString()))
                {
                    if (int.TryParse(row.Cells["EdadMinimaMeses"].Value.ToString(), out int tempMin))
                        edadMinima = tempMin;
                    else
                    {
                        MessageBox.Show("El campo 'Edad Mínima (meses)' debe ser numérico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (row.Cells["EdadMaximaMeses"].Value != null && !string.IsNullOrEmpty(row.Cells["EdadMaximaMeses"].Value.ToString()))
                {
                    if (int.TryParse(row.Cells["EdadMaximaMeses"].Value.ToString(), out int tempMax))
                        edadMaxima = tempMax;
                    else
                    {
                        MessageBox.Show("El campo 'Edad Máxima (meses)' debe ser numérico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                detalles.Add(new DetalleVacuna
                {
                    Dosis = dosis,
                    Medida = row.Cells["Medida"].Value.ToString(),
                    FrecuenciaIntervalo = intervalo,
                    FrecuenciaUnidad = row.Cells["FrecuenciaUnidad"].Value.ToString(),
                    NumeroDosis = numeroDosis,
                    EdadMinimaMeses = edadMinima,
                    EdadMaximaMeses = edadMaxima,
                    ViaAdministracion = row.Cells["ViaAdministracion"].Value.ToString(),
                    ArticuloID = Convert.ToInt32(row.Cells["ArticuloID"].Value)
                });
            }

            bool exito = VacunaBLL.GuardarVacunaCompleta(nuevaVacuna, detalles);
           
            if (exito)
            {
                MessageBox.Show("Vacuna registrada correctamente.");
                LimpiarFormulario();  // Limpiar después de guardar
            }
            else
            {
                MessageBox.Show("Error al registrar la vacuna.");
            }
        }
        private void LimpiarFormulario()
        {
            // Limpiar TextBox
            txtNombre.Text = string.Empty;
            txtDescripcion.Text = string.Empty;

            // Resetear ComboBox principales
            if (cmbEnfermedad.Items.Count > 0)
                cmbEnfermedad.SelectedIndex = 0;

            if (cmbEspecie.Items.Count > 0)
                cmbEspecie.SelectedIndex = 0;

            // Limpiar DataGridView Detalles
            dgvDetalles.Rows.Clear();
        }

    }
}
