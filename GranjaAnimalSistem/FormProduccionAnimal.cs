using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DALL.Models;
using System.Collections;
using System.Data.Entity;




namespace GranjaAnimalSistem
{
    public partial class FormProduccionAnimal: Form
    {

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public int UsuarioActualID { get; set; }
        public FormProduccionAnimal(int UsuarioID)
        {
            InitializeComponent();
            btnEliminarFila.Click += btnEliminarFila_Click;
            UsuarioActualID = UsuarioID;

        }


        private bool cargandoCombo = true;


        public void CargarDatos()
        {
            

            cbTipoProduccion.DataSource = db.TipoProduccion.ToList();
            cbTipoProduccion.DisplayMember = "Nombre";
            cbTipoProduccion.ValueMember = "TipoProduccionID";
            cbTipoProduccion.SelectedIndex = -1;
            cargandoCombo = false;

            dgvDetallesProduccion.Columns.Clear();
            dgvDetallesProduccion.Columns.Add("AnimalID", "Animal");
            dgvDetallesProduccion.Columns.Add("Cantidad", "Cantidad Producida");
           
            // Crear columna ComboBox para Tipo de Medida
            var colTipoMedida = new DataGridViewComboBoxColumn();
            colTipoMedida.Name = "TipoMedida";
            colTipoMedida.HeaderText = "Tipo de Medida";
            colTipoMedida.Items.AddRange("Litros", "Kilogramos", "Unidades"); // Puedes agregar más si deseas
            colTipoMedida.FlatStyle = FlatStyle.Flat;
            dgvDetallesProduccion.Columns.Add(colTipoMedida);

            // Crear columna de tipo ComboBox para Clasificación
            var colClasificacion = new DataGridViewComboBoxColumn();
            colClasificacion.Name = "Clasificacion";
            colClasificacion.HeaderText = "Clasificación";
            colClasificacion.Items.AddRange("A", "B", "C", "Extra", "Primera", "Segunda"); // Puedes personalizar más

            dgvDetallesProduccion.Columns.Add(colClasificacion);

            dgvDetallesProduccion.Columns["AnimalID"].Width = 150;
            EstilosDataGridView();

        }
 
       
        private void FormProduccionAnimal_Load(object sender, EventArgs e)
        {
            CargarDatos();
            dtpFechaProduccion.Value = DateTime.Today;

        }

        private void EstilosDataGridView()
        {
            dgvDetallesProduccion.DefaultCellStyle.ForeColor = Color.Black;
            dgvDetallesProduccion.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvDetallesProduccion.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            dgvDetallesProduccion.EnableHeadersVisualStyles = false;
        }


        private void ActualizarTotalProduccion()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvDetallesProduccion.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["Cantidad"].Value != null &&
                    decimal.TryParse(row.Cells["Cantidad"].Value.ToString(), out decimal cantidad))
                {
                    total += cantidad;
                }
            }

            lblTotalProduccion.Text = $"{total:N2}";
        }

        private void btnAgregarDetalles_Click(object sender, EventArgs e)
        {
            var tipoProduccion = cbTipoProduccion.Text;

            if (tipoProduccion == "Leche")
            {
                var animalSelect = new FrmSeleccionAnimal();
                if (animalSelect.ShowDialog() == DialogResult.OK)
                {
                    int animalId = animalSelect.AnimalID;
                    string animalNombre = animalSelect.AnimalNombre;

                    dgvDetallesProduccion.Rows.Add(animalId, 0, "Litros", "");
                }
            }
            else if (tipoProduccion == "Huevos")
            {
                if (dgvDetallesProduccion.Rows.Count > 0)
                {
                    MessageBox.Show("Solo se permite un registro para huevos por producción.");
                    return;
                }
                int rowIndex = dgvDetallesProduccion.Rows.Add(null, 0, "Kilogramos", "");

                DataGridViewRow nuevaFila = dgvDetallesProduccion.Rows[rowIndex];
                nuevaFila.Cells["AnimalID"].ReadOnly = true;  // Bloquea AnimalID
            }


            ActualizarTotalProduccion(); // <- Llama este método
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (dgvDetallesProduccion.Rows.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un detalle.");
                return;
            }

            try
            {

                foreach (DataGridViewRow row in dgvDetallesProduccion.Rows)
                {
                    if (row.IsNewRow) continue;

                    if (row.Cells["Cantidad"].Value == null || string.IsNullOrWhiteSpace(row.Cells["Cantidad"].Value.ToString()))
                    {
                        MessageBox.Show("Existen filas sin cantidad producida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (row.Cells["TipoMedida"].Value == null || string.IsNullOrWhiteSpace(row.Cells["TipoMedida"].Value.ToString()))
                    {
                        MessageBox.Show("Existen filas sin tipo de medida especificado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (row.Cells["Clasificacion"].Value == null || string.IsNullOrWhiteSpace(row.Cells["Clasificacion"].Value.ToString()))
                    {
                        MessageBox.Show("Existen filas sin clasificación especificada.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (cbTipoProduccion.SelectedIndex == -1 || cbTipoProduccion.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un Tipo de Producción.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                var produccion = new ProduccionAnimal
                {
                    TipoProduccionID = (int)cbTipoProduccion.SelectedValue,
                    FechaProduccion = dtpFechaProduccion.Value.Date,
                    FechaRegistro = DateTime.Now,
                    Observaciones = txtObservaciones.Text,
                    UsuarioID = UsuarioActualID
                };

                decimal total = 0;

                foreach (DataGridViewRow row in dgvDetallesProduccion.Rows)
                {
                    if (row.IsNewRow) continue;

                    var detalle = new DetallesProduccionAnimal
                    {
                        AnimalID = row.Cells["AnimalID"].Value != null ? Convert.ToInt32(row.Cells["AnimalID"].Value) : (int?)null,
                        CantidadProducida = Convert.ToDecimal(row.Cells["Cantidad"].Value),
                        TipoMedida = row.Cells["TipoMedida"].Value?.ToString(),
                        Clasificacion = row.Cells["Clasificacion"].Value?.ToString()
                    };

                    total += detalle.CantidadProducida.GetValueOrDefault();
                    produccion.DetallesProduccionAnimal.Add(detalle);
                }

                // 🔴 VALIDACIÓN CRÍTICA: Que tenga detalles
                if (produccion.DetallesProduccionAnimal.Count == 0)
                {
                    MessageBox.Show("No se ha agregado ningún detalle válido a la producción.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                produccion.TotalProduccion = total;

                db.ProduccionAnimal.Add(produccion);
                db.SaveChanges();

                MessageBox.Show("Producción registrada correctamente.");
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void LimpiarFormulario()
        {
            dtpFechaProduccion.Value = DateTime.Today;
            cbTipoProduccion.SelectedIndex = -1;
            txtObservaciones.Clear();
            dgvDetallesProduccion.Rows.Clear();
            lblTotalProduccion.Text = "Total: 0.00";
        }

        private void dgvDetallesProduccion_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            ActualizarTotalProduccion();
        }

        private void btnEliminarFila_Click(object sender, EventArgs e)
        {
            if (dgvDetallesProduccion.CurrentRow != null &&
         !dgvDetallesProduccion.CurrentRow.IsNewRow &&
         dgvDetallesProduccion.SelectedRows.Count > 0)
            {
                var confirm = MessageBox.Show("¿Está seguro de eliminar la fila seleccionada?",
                                              "Confirmar eliminación",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Warning);
                if (confirm == DialogResult.Yes)
                {
                    dgvDetallesProduccion.Rows.RemoveAt(dgvDetallesProduccion.CurrentRow.Index);
                    ActualizarTotalProduccion(); // Actualiza el total luego de eliminar
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una fila válida para eliminar.");
            }
        }

        private void cbTipoProduccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoCombo || cbTipoProduccion.SelectedIndex == -1)
                return;

            string tipo = cbTipoProduccion.Text;

            if (tipo == "Leche")
            {
                MessageBox.Show("⚠ Producción de Leche:\nDebe seleccionar los animales individualmente y asignar su producción correspondiente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (tipo == "Huevos")
            {
                MessageBox.Show("⚠ Producción de Huevos:\nNo se deben seleccionar animales. Se registrará como una producción general.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Txt_KeyPress_Numeros(object sender, KeyPressEventArgs e)
        {
            // Permitir solo dígitos, backspace y un solo punto decimal
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            TextBox txt = sender as TextBox;

            // Solo permitir un punto decimal
            if (e.KeyChar == '.' && txt.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void dgvDetallesProduccion_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvDetallesProduccion.CurrentCell.ColumnIndex == dgvDetallesProduccion.Columns["Cantidad"].Index)
            {
                TextBox txt = e.Control as TextBox;
                if (txt != null)
                {
                    txt.KeyPress -= Txt_KeyPress_Numeros; // Para evitar múltiples suscripciones
                    txt.KeyPress += Txt_KeyPress_Numeros;
                }
            }
            else
            {
                TextBox txt = e.Control as TextBox;
                if (txt != null)
                {
                    txt.KeyPress -= Txt_KeyPress_Numeros; // Quitar restricción si no es columna Cantidad
                }
        }   }
    }
}
