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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FormProveedores: Form
    {

     Proveedor objProveedor = new Proveedor();
        public FormProveedores()
        {
            InitializeComponent();
        }

        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public void CargarDatos()
        {

            dataGridViewProveedor.DataSource = db.Proveedor
               .Select(td => new {
                   td.ProveedorID,
                   td.Nombre,
                   td.Contacto,
                   td.RNC,
                   td.Dirección,
                   td.FechaRegistro,
               }).ToList();
            
        }


        private void FormProveedores_Load(object sender, EventArgs e)
        {
            CargarDatos();

            // Asociar KeyPress para solo letras
            textBoxNombre.KeyPress += SoloLetras_KeyPress;
            textBoxContacto.KeyPress += SoloNumeros_KeyPress;

            // Asociar KeyPress para solo números
            textBoxRNC.KeyPress += SoloNumeros_KeyPress;

            // Bloquear edición en el ID
            textBoxID.KeyPress += NoPermitirEscritura_KeyPress;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validación: Asegurarse de que el ID esté presente y sea un número válido
                if (string.IsNullOrWhiteSpace(textBoxID.Text))
                {
                    MessageBox.Show("Debe seleccionar un proveedor de la tabla para poder actualizar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Sale del método si no hay ID para actualizar
                }

                int proveedorID;
                if (!int.TryParse(textBoxID.Text, out proveedorID))
                {
                    MessageBox.Show("El ID del proveedor no es un número válido.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBoxID.Focus();
                    return; // Sale del método si el ID no es válido
                }

                if (textBoxNombre.Text.Length < 3)
                {
                    MessageBox.Show("El nombre debe tener al menos 3 caracteres.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBoxNombre.Focus();
                    return;
                }

                if (textBoxRNC.Text.Length != 9) // O la longitud del RNC en tu país
                {
                    MessageBox.Show("El RNC debe tener 9 dígitos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBoxRNC.Focus();
                    return;
                }


                // 2. Asignar los valores de los TextBox al objeto objProveedor
                objProveedor.ProveedorID = proveedorID; // Asigna el ID validado
                objProveedor.Nombre = Convert.ToString(textBoxNombre.Text);
                objProveedor.Contacto = Convert.ToString(textBoxContacto.Text);
                objProveedor.Dirección = Convert.ToString(textBoxDireccion.Text);
                objProveedor.RNC = Convert.ToString(textBoxRNC.Text);
                objProveedor.FechaRegistro = DateTime.Now;

                // 3. Llamar a la lógica de negocio para actualizar el proveedor
                ProveedoresBLL.ActualizarProveedor(objProveedor);

                // 4. Mostrar mensaje de éxito y actualizar la UI
                MessageBox.Show("Registro actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos(); // Recarga los datos en el DataGridView
                LimpiarCampos(); // Limpia los campos del formulario
            }
            catch (Exception ex)
            {
                // 5. Manejo de errores
                // Es crucial registrar el error para depuración (ej. Console.WriteLine(ex.ToString());)
                MessageBox.Show("Ha ocurrido un error al intentar actualizar el proveedor: " + ex.Message,
                                "Mensaje de Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            textBoxID.Text = "";
            textBoxNombre.Text = "";
            textBoxContacto.Text = "";
            textBoxDireccion.Text = "";
            textBoxRNC.Text = "";
            textBoxID.Focus(); // O el campo que quieras que tenga el foco
        }

        private void dataGridViewProveedor_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica que se haya hecho clic en una fila válida (no en la cabecera)
            if (e.RowIndex >= 0)
            {
                // Obtiene la fila completa en la que se hizo clic
                DataGridViewRow row = dataGridViewProveedor.Rows[e.RowIndex];

                // Asigna los valores de las celdas a los TextBox

                textBoxID.Text = Convert.ToString(row.Cells["ProveedorID"].Value);
                textBoxNombre.Text = Convert.ToString(row.Cells["Nombre"].Value);
                textBoxContacto.Text = Convert.ToString(row.Cells["Contacto"].Value);
                textBoxDireccion.Text = Convert.ToString(row.Cells["Dirección"].Value); 
                textBoxRNC.Text = Convert.ToString(row.Cells["RNC"].Value);
            }
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            try
            {
                // Validación de campos obligatorios
                if (string.IsNullOrWhiteSpace(textBoxNombre.Text))
                {
                    MessageBox.Show("El nombre del proveedor es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBoxNombre.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxContacto.Text))
                {
                    MessageBox.Show("El contacto del proveedor es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBoxContacto.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxDireccion.Text))
                {
                    MessageBox.Show("La dirección del proveedor es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBoxDireccion.Focus();
                    return;
                }

                // Validación condicional para RNC
                if (string.IsNullOrWhiteSpace(textBoxRNC.Text))
                {
                    DialogResult resultado = MessageBox.Show(
                        "El RNC está vacío. ¿Desea continuar de todas formas?",
                        "Confirmar sin RNC",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (resultado == DialogResult.No)
                    {
                        textBoxRNC.Focus();
                        return;
                    }
                }

                // Confirmación antes de guardar
                var confirmacion = MessageBox.Show("¿Está seguro que desea guardar este proveedor?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmacion != DialogResult.Yes)
                    return;
                // así que lo establecemos a 0 o al valor por defecto para indicar que es nuevo.
                objProveedor.ProveedorID = 0;
                objProveedor.Nombre = Convert.ToString(textBoxNombre.Text);
                objProveedor.Contacto = Convert.ToString(textBoxContacto.Text);
                objProveedor.Dirección = Convert.ToString(textBoxDireccion.Text);
                objProveedor.RNC = Convert.ToString(textBoxRNC.Text);
                objProveedor.FechaRegistro = DateTime.Now;

                // 3. Llamar a la lógica de negocio para crear el proveedor
                ProveedoresBLL.CrearProveedor(objProveedor);

                // 4. Mostrar mensaje de éxito y actualizar la UI
                MessageBox.Show("Registro guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos(); // Recarga los datos en el DataGridView
                LimpiarCampos(); // Limpia los campos del formulario
            }
            catch (Exception ex)
            {
                // 5. Manejo de errores
                // Es crucial registrar el error para depuración (ej. Console.WriteLine(ex.ToString());)
                MessageBox.Show("Ha ocurrido un error al intentar guardar el proveedor: " + ex.Message,
                                "Mensaje de Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Permitir solo letras y espacio (Nombre, Contacto)
        private void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        // Permitir solo números (RNC)
        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // No permitir escritura en el ID
        private void NoPermitirEscritura_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void textBoxContacto_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
    }
}
