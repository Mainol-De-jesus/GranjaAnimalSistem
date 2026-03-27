using BLL;
using DALL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Security;
using System.Windows.Forms;
using static TheArtOfDevHtmlRenderer.Adapters.RGraphicsPath;

namespace GranjaAnimalSistem
{
    public partial class FormAgregarActualizarUsuario: Form
    {
        private int usuarioID; // Lo usarás al guardar cambios para saber si es una edición
        private bool esNuevoRegistro;
        public FormAgregarActualizarUsuario(int idUsuario, string nombre, string cedula, string correo, string direccion, string contraseña, string estatus, int rolID, DateTime fechaRegistro)
        {
            InitializeComponent();

            esNuevoRegistro = (idUsuario == 0);

            if (esNuevoRegistro)
            {
                // Nuevo usuario: ocultar control para activar edición y habilitar edición directamente
                chkEditar.Visible = false;
                labelEditar.Visible = false;
                EstablecerModoEdicion(true);
            }
            else
            {
                // Edición de usuario: mostrar control para activar edición y bloquear edición por defecto
                chkEditar.Visible = true;
                labelEditar.Visible = true;
                chkEditar.Checked = false;
                EstablecerModoEdicion(false);

                // Cargar valores en controles...
                textUsuarioID.Text = idUsuario.ToString();
                textNombreUsuario.Text = nombre;
                textCedulaUsuario.Text = cedula;
                textCorreoUsuario.Text = correo;
                textDireccionUsuario.Text = direccion;
                textContraseñaUsuario.Text = contraseña;
                comboBoxEstatus.SelectedItem = estatus;
                comboBoxRol.SelectedValue = rolID;
            }

            this.textCedulaUsuario.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textCedulaUsuario_KeyPress);

        }

        private void EstablecerModoEdicion(bool habilitar)
        {
            // Bloquear o desbloquear controles manualmente según los nombres de tus controles
            textNombreUsuario.Enabled = habilitar;
            textDireccionUsuario.Enabled = habilitar;
            textCorreoUsuario.Enabled = habilitar;
            textCedulaUsuario.Enabled = habilitar;
            textContraseñaUsuario.Enabled = habilitar;
            comboBoxEstatus.Enabled = habilitar;
            comboBoxRol.Enabled = habilitar;
            btnGuardarUsuario2.Enabled = habilitar;
        }
        private void FormAgregarActualizarUsuario_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }


        public void CargarDatos()
        {
            try
            {
                // Configurar como DropDownList para no permitir texto libre
                comboBoxRol.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBoxEstatus.DropDownStyle = ComboBoxStyle.DropDownList;

                // Cargar Roles con "----Seleccionar----"
                var roles = RolBLL.GetAllRoles()
                    .Select(r => new
                    {
                        RolID = (int)r.GetType().GetProperty("RolID").GetValue(r),
                        Nombre = (string)r.GetType().GetProperty("Nombre").GetValue(r)
                    })
                    .ToList();

                // Insertar item de selección manualmente
                roles.Insert(0, new { RolID = 0, Nombre = "----Seleccionar----" });

                comboBoxRol.DisplayMember = "Nombre";
                comboBoxRol.ValueMember = "RolID";
                comboBoxRol.DataSource = roles;
                comboBoxRol.SelectedIndex = 0;


                // Cargar Estatus con "----Seleccionar----"
                comboBoxEstatus.Items.Clear();
                comboBoxEstatus.Items.Add("----Seleccionar----");
                comboBoxEstatus.Items.Add("Activo");
                comboBoxEstatus.Items.Add("Pendiente");
                comboBoxEstatus.Items.Add("Inactivo");
                comboBoxEstatus.SelectedIndex = 0;
            }
            catch (Exception e)
            {
                MessageBox.Show("Ha ocurrido un error: " + e.Message);
            }
        }


        // funcion para encriptar contraseña
        public static string EncriptarContraseña(string contraseña)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(contraseña);
                byte[] hash = sha256.ComputeHash(bytes);

                // Convertimos el hash a string hexadecimal
                StringBuilder resultado = new StringBuilder();
                foreach (byte b in hash)
                    resultado.Append(b.ToString("x2"));

                return resultado.ToString();
            }
        }
        
        // funcion para darle seguridad a la contraseña con simbolos y caracteres especiales
        private bool ValidarContraseñaFuerte(string contraseña)
        {
            // Al menos 8 caracteres, una mayúscula, una minúscula, un número y un símbolo
            string patron = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$";
            return Regex.IsMatch(contraseña, patron);
        }


        private void btnGuardarUsuario2_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Validaciones de campos obligatorios
                if (string.IsNullOrWhiteSpace(textNombreUsuario.Text) ||
                    string.IsNullOrWhiteSpace(textCedulaUsuario.Text) ||
                    string.IsNullOrWhiteSpace(textCorreoUsuario.Text) ||
                    string.IsNullOrWhiteSpace(textContraseñaUsuario.Text) ||
                    comboBoxRol.SelectedIndex <= 0 ||
                    comboBoxEstatus.SelectedIndex <= 0)
                {
                    MessageBox.Show("Todos los campos son obligatorios. Por favor, complete la información.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxRol.SelectedValue == null || Convert.ToInt32(comboBoxRol.SelectedValue) == 0)
                {
                    MessageBox.Show("Debe seleccionar un Rol válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                // Validar que la Cédula contenga solo números
                if (!Regex.IsMatch(textCedulaUsuario.Text, @"^\d+$"))
                {
                    MessageBox.Show("La Cédula debe contener solo números.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                // Validar formato de correo electrónico
                if (!Regex.IsMatch(textCorreoUsuario.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("El formato del correo electrónico no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Confirmación antes de guardar
                var confirmacion = MessageBox.Show("¿Desea guardar los cambios?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmacion != DialogResult.Yes)
                    return;

                // Crear objeto usuario
                Usuarios objUsuarios = new Usuarios();

                bool esNuevo = string.IsNullOrWhiteSpace(textUsuarioID.Text);

                objUsuarios.NombreUsuario = textNombreUsuario.Text.Trim();
                objUsuarios.Cedula = textCedulaUsuario.Text.Trim();
                objUsuarios.CorreoElectronico = textCorreoUsuario.Text.Trim();
                objUsuarios.Direccion = textDireccionUsuario.Text.Trim();

                // Validar contraseña (encriptación si es necesario)
                if (textContraseñaUsuario.Text.Length < 64 ||
                    !Regex.IsMatch(textContraseñaUsuario.Text, @"\A\b[0-9a-fA-F]+\b\Z"))
                {
                    if (!ValidarContraseñaFuerte(textContraseñaUsuario.Text))
                    {
                        MessageBox.Show("La contraseña debe tener al menos:\n- 8 caracteres\n- 1 mayúscula\n- 1 minúscula\n- 1 número\n- 1 símbolo", "Contraseña débil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    objUsuarios.Contraseña = EncriptarContraseña(textContraseñaUsuario.Text);
                }
                else
                {
                    objUsuarios.Contraseña = textContraseñaUsuario.Text;
                }

                // Validación del Rol seleccionado
                if (comboBoxRol.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un rol válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                objUsuarios.RolID = Convert.ToInt16(comboBoxRol.SelectedValue);

                objUsuarios.Estatus = comboBoxEstatus.SelectedItem.ToString();
                objUsuarios.FechaRegistroUsuario = DateTime.Now;

                // Guardar (Crear o Actualizar)
                if (esNuevo)
                {
                    UsuariosBLL.CrearUsuario(objUsuarios);
                }
                else
                {
                    objUsuarios.UsuarioID = Convert.ToInt16(textUsuarioID.Text);
                    UsuariosBLL.ActualizarUsuarios(objUsuarios);
                }

                MessageBox.Show("Registro guardado correctamente.");
                LimpiarFormulario();
                CargarDatos();
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                if (ex.InnerException != null)
                    error += "\n" + ex.InnerException.Message;
                if (ex.InnerException?.InnerException != null)
                    error += "\n" + ex.InnerException.InnerException.Message;

                MessageBox.Show("Ha ocurrido un error al agregar el usuario:\n" + error, "Mensaje de error");
            }
        }

        private void LimpiarFormulario()
        {
            textUsuarioID.Clear();
            textNombreUsuario.Clear();
            textCedulaUsuario.Clear();
            textCorreoUsuario.Clear();
            textDireccionUsuario.Clear();
            textContraseñaUsuario.Clear();
            comboBoxRol.SelectedIndex = -1;
            comboBoxEstatus.SelectedIndex = 0;
        }

        private void chkEditar_CheckedChanged(object sender, EventArgs e)
        {
            EstablecerModoEdicion(chkEditar.Checked);
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textCedulaUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números y teclas de control (Backspace, Delete, etc.)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            // Limitar a 11 caracteres (incluyendo los que ya están escritos)
            if (!char.IsControl(e.KeyChar) && textCedulaUsuario.Text.Length >= 11)
            {
                e.Handled = true;
            }
        }
    }
}
