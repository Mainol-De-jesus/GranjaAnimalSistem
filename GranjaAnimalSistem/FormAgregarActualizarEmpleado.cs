using BLL;
using DALL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace GranjaAnimalSistem
{
    public partial class FormAgregarActualizarEmpleado: Form
    {
        Empleados oEmpleados = new Empleados();
        Puestos oPuestos = new Puestos();

        public int UsuarioActualID { get; set; }
        public FormAgregarActualizarEmpleado(int UsuarioID, int? id, string nombre, string apellidos, string cedula, string telefono,
            string direccion, string estatus, int? puestoID, string sexo, DateTime fechaNac)
        {
            InitializeComponent();
            UsuarioActualID = UsuarioID;

            // Si id es null, el TextBox queda vacío, si no muestra el valor
            textEmpleadoID.Text = id.HasValue ? id.Value.ToString() : "";

            textNombreEmpleado.Text = nombre;
            textApellidoEmpleado.Text = apellidos;
            textCedulaEmpleado.Text = cedula;
            textTelefonoEmpleado.Text = telefono;
            textDireccionEmpleado.Text = direccion;
            comboBoxSexo.Text = sexo;
            comboBoxEstatus.Text = estatus;
            // Para comboBoxPuesto, si puestoID tiene valor, selecciona ese valor, si no, no seleccionar nada
            if (puestoID.HasValue)
                comboBoxPuesto.SelectedValue = puestoID.Value;
            else
                comboBoxPuesto.SelectedIndex = -1;

            DateTimePickerFechaNac.Value = fechaNac;
        }

        private void FormAgregarActualizarEmpleado_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        public void CargarDatos()
        {
            try
            {
                // Configurar ComboBoxes como DropDownList (solo selección)
                comboBoxPuesto.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBoxEstatus.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBoxSexo.DropDownStyle = ComboBoxStyle.DropDownList;

                // Cargar Puestos
                var puestos = PuestosBLL.GetAllPuestos();
                puestos.Insert(0, new Puestos { PuestoID = 0, NombrePuesto = "----Seleccionar----" }); // Insertar opción al inicio

                comboBoxPuesto.DisplayMember = "NombrePuesto";
                comboBoxPuesto.ValueMember = "PuestoID";
                comboBoxPuesto.DataSource = puestos;
                comboBoxPuesto.SelectedIndex = 0;

                // Cargar Estatus
                comboBoxEstatus.Items.Clear();
                comboBoxEstatus.Items.Add("----Seleccionar----");
                comboBoxEstatus.Items.Add("Activo");
                comboBoxEstatus.Items.Add("Inactivo");
                comboBoxEstatus.Items.Add("Pendiente");
                comboBoxEstatus.SelectedIndex = 0;

                // Cargar Sexo
                comboBoxSexo.Items.Clear();
                comboBoxSexo.Items.Add("----Seleccionar----");
                comboBoxSexo.Items.Add("M");
                comboBoxSexo.Items.Add("F");
                comboBoxSexo.SelectedIndex = 0;
            }
            catch (Exception e)
            {
                MessageBox.Show("Ha ocurrido un error: " + e.Message);
            }
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones de campos obligatorios
                if (string.IsNullOrWhiteSpace(textNombreEmpleado.Text))
                {
                    MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textApellidoEmpleado.Text))
                {
                    MessageBox.Show("El apellido es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textCedulaEmpleado.Text) || !Regex.IsMatch(textCedulaEmpleado.Text, @"^\d{11}$"))
                {
                    MessageBox.Show("La cédula debe contener exactamente 11 dígitos numéricos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textTelefonoEmpleado.Text) || textTelefonoEmpleado.Text.Length != 10)
                {
                    MessageBox.Show("El teléfono debe contener exactamente 10 dígitos numéricos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxPuesto.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar un puesto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxEstatus.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar un estatus.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxSexo.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar el sexo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Empleados oEmpleados = new Empleados();

                string telefonoFormateado = $"({textTelefonoEmpleado.Text.Substring(0, 3)})-{textTelefonoEmpleado.Text.Substring(3, 3)}-{textTelefonoEmpleado.Text.Substring(6, 4)}";

                // Nuevo Empleado
                if (string.IsNullOrEmpty(textEmpleadoID.Text))
                {
                    oEmpleados.Nombres = textNombreEmpleado.Text.Trim();
                    oEmpleados.Apellidos = textApellidoEmpleado.Text.Trim();
                    oEmpleados.Cédula = textCedulaEmpleado.Text.Trim();
                    oEmpleados.Telefono = textTelefonoEmpleado.Text.Trim();
                    oEmpleados.Direccion = textDireccionEmpleado.Text.Trim();
                    oEmpleados.PuestoID = Convert.ToInt32(comboBoxPuesto.SelectedValue);
                    oEmpleados.Estatus = comboBoxEstatus.SelectedItem.ToString();
                    oEmpleados.FechaRegistro = DateTime.Now;
                    oEmpleados.Sexo = comboBoxSexo.SelectedItem.ToString();
                    oEmpleados.FechaNacimiento = DateTimePickerFechaNac.Value;
                    oEmpleados.UsuarioID = UsuarioActualID;

                    EmpleadosBLL.CrearEmpleado(oEmpleados);
                }
                else // Actualizar Empleado
                {
                    oEmpleados.EmpleadoID = Convert.ToInt32(textEmpleadoID.Text);
                    oEmpleados.Nombres = textNombreEmpleado.Text.Trim();
                    oEmpleados.Apellidos = textApellidoEmpleado.Text.Trim();
                    oEmpleados.Cédula = textCedulaEmpleado.Text.Trim();
                    oEmpleados.Telefono = textTelefonoEmpleado.Text.Trim();
                    oEmpleados.Direccion = textDireccionEmpleado.Text.Trim();
                    oEmpleados.PuestoID = Convert.ToInt32(comboBoxPuesto.SelectedValue);
                    oEmpleados.Estatus = comboBoxEstatus.SelectedItem.ToString();
                    oEmpleados.FechaRegistro = DateTime.Now;
                    oEmpleados.Sexo = comboBoxSexo.SelectedItem.ToString();
                    oEmpleados.FechaNacimiento = DateTimePickerFechaNac.Value;
                    oEmpleados.UsuarioID = UsuarioActualID;

                    EmpleadosBLL.ActualizarEmpleado(oEmpleados);
                }

                MessageBox.Show("Registro guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                string error = ex.Message;
                if (ex.InnerException != null)
                    error += "\n" + ex.InnerException.Message;
                if (ex.InnerException?.InnerException != null)
                    error += "\n" + ex.InnerException.InnerException.Message;

                MessageBox.Show("Ha ocurrido un error al agregar el empleado:\n" + error, "Mensaje de error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textCedulaEmpleado_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Solo permitir números
            }
        }

        private void textTelefonoEmpleado_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Solo permite números
            }
        }
    }
}
