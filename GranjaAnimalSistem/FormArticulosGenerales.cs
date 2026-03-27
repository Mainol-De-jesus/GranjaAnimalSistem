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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GranjaAnimalSistem
{
    public partial class FormArticulosGenerales: Form
    {
        private FormularioPrincipal mainForm;
        public FormArticulosGenerales(FormularioPrincipal mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
        }

        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        private void FormArticulosGenerales_Load(object sender, EventArgs e)
        {
            CargarDatos();
            CargarArticulos();
            // Asociar eventos KeyPress a los TextBox de Stock
            textBoxStockMinimo.KeyPress += SoloNumeros_KeyPress;
            textBoxStockMaximo.KeyPress += SoloNumeros_KeyPress;
        }

        private void CargarArticulos()
        {
            var articulo = (from i in db.Articulo
                            join a in db.TipoArticulo on i.TipoArticuloID equals a.TipoArticuloID
                            select new
                            {
                                i.ArticuloID,
                                TipoArticulo = a.NombreArticulo,
                                i.Nombre,
                                i.Presentacion,
                                i.StockMaximo,
                                i.StockMinimo,
                                i.Descripcion,
                                i.FechaRegistro,
                            }).ToList();

            dataGridViewArticulos.DataSource = articulo;
        }

        public void CargarDatos()
        {
            comboBoxTipoArticulo.DataSource = db.TipoArticulo.ToList();
            comboBoxTipoArticulo.DisplayMember = "NombreArticulo";
            comboBoxTipoArticulo.ValueMember = "TipoArticuloID";

            comboBoxPresentacion.Items.Add("Frasco");
            comboBoxPresentacion.Items.Add("Sacos");
            comboBoxPresentacion.Items.Add("Unidad");
            comboBoxPresentacion.Items.Add("Cajas");


        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones iniciales
                if (string.IsNullOrWhiteSpace(textBoxNombre.Text))
                {
                    MessageBox.Show("El nombre del artículo es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxTipoArticulo.SelectedValue == null || !int.TryParse(comboBoxTipoArticulo.SelectedValue.ToString(), out int tipoArticuloID))
                {
                    MessageBox.Show("Debe seleccionar un tipo de artículo válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxPresentacion.SelectedItem == null)
                {
                    MessageBox.Show("La presentación es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(textBoxStockMinimo.Text, out int stockMinimo) || stockMinimo <= 0)
                {
                    MessageBox.Show("El Stock Mínimo debe ser un número válido y mayor que cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(textBoxStockMaximo.Text, out int stockMaximo) || stockMaximo <= 0)
                {
                    MessageBox.Show("El Stock Máximo debe ser un número válido y mayor que cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (stockMinimo > stockMaximo)
                {
                    MessageBox.Show("El stock mínimo no puede ser mayor que el stock máximo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Crear objeto Articulo
                Articulo articulo = new Articulo
                {
                    Nombre = textBoxNombre.Text.Trim(),
                    TipoArticuloID = tipoArticuloID,
                    Presentacion = comboBoxPresentacion.SelectedItem.ToString(),
                    Descripcion = textBoxDescripcion.Text.Trim(),
                    StockMinimo = stockMinimo,
                    StockMaximo = stockMaximo,
                    FechaRegistro = DateTime.Now
                };

                // Guardar en la base de datos
                ArticulosBLL.Crear(articulo);
                MessageBox.Show("Artículo guardado correctamente.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Obtener el ID del artículo recién creado
                int articuloID = articulo.ArticuloID;  // Si tu BLL devuelve el ID, úsalo aquí

                // Abrir FormUbicacionFisica y forzar a agregar la ubicación
                FormCrearUbicacionFisica formUbicacion = new FormCrearUbicacionFisica(articuloID);
                formUbicacion.ShowDialog();  // Bloquea hasta cerrar la ubicación


                // Refrescar interfaz
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar artículo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar ID
                if (string.IsNullOrWhiteSpace(textBoxID.Text) || !int.TryParse(textBoxID.Text, out int articuloID))
                {
                    MessageBox.Show("Debe seleccionar un artículo válido para actualizar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validar campos obligatorios
                if (string.IsNullOrWhiteSpace(textBoxNombre.Text))
                {
                    MessageBox.Show("El nombre del artículo es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxTipoArticulo.SelectedValue == null || !int.TryParse(comboBoxTipoArticulo.SelectedValue.ToString(), out int tipoArticuloID))
                {
                    MessageBox.Show("Debe seleccionar un tipo de artículo válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxPresentacion.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar una presentación.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(textBoxStockMinimo.Text, out int stockMinimo) || stockMinimo <= 0)
                {
                    MessageBox.Show("El stock mínimo debe ser un número válido y mayor que cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(textBoxStockMaximo.Text, out int stockMaximo) || stockMaximo <= 0)
                {
                    MessageBox.Show("El stock máximo debe ser un número válido y mayor que cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (stockMinimo > stockMaximo)
                {
                    MessageBox.Show("El stock mínimo no puede ser mayor que el stock máximo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Crear el objeto con los nuevos datos
                Articulo articulo = new Articulo
                {
                    ArticuloID = articuloID,
                    Nombre = textBoxNombre.Text.Trim(),
                    TipoArticuloID = tipoArticuloID,
                    Presentacion = comboBoxPresentacion.SelectedItem.ToString(),
                    Descripcion = textBoxDescripcion.Text.Trim(),
                    StockMinimo = stockMinimo,
                    StockMaximo = stockMaximo
                };

                // Actualizar
                ArticulosBLL.Actualizar(articulo);
                MessageBox.Show("Artículo actualizado correctamente.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar el artículo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LimpiarCampos()
        {
            textBoxID.Clear();
            textBoxNombre.Clear();
            comboBoxPresentacion.SelectedIndex = -1;
            comboBoxTipoArticulo.SelectedIndex = -1;
            textBoxDescripcion.Clear();
            textBoxStockMaximo.Clear();
            textBoxStockMinimo.Clear();
        }

        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números y tecla de borrar (backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;  // Bloquea la tecla
            }
        }


        private void dataGridViewArticulos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewArticulos.Rows[e.RowIndex];

                textBoxID.Text = row.Cells["ArticuloID"].Value?.ToString() ?? string.Empty;
                textBoxNombre.Text = row.Cells["Nombre"].Value?.ToString() ?? string.Empty;

                // Aquí debes usar el ID real, no el nombre del tipo
                // Si necesitas usar TipoArticuloID, agrégalo en el select
                var tipoArticuloNombre = row.Cells["TipoArticulo"].Value?.ToString();
                comboBoxTipoArticulo.SelectedIndex = comboBoxTipoArticulo.FindStringExact(tipoArticuloNombre);

                comboBoxPresentacion.SelectedItem = row.Cells["Presentacion"].Value?.ToString() ?? string.Empty;
                textBoxStockMinimo.Text = row.Cells["StockMinimo"].Value?.ToString() ?? "0";
                textBoxStockMaximo.Text = row.Cells["StockMaximo"].Value?.ToString() ?? "0";
                textBoxDescripcion.Text = row.Cells["Descripcion"].Value?.ToString() ?? string.Empty;
            }
        }
    }
}
