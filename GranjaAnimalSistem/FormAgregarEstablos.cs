using BLL;
using DALL.Models;
using GMap.NET.WindowsForms;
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
    public partial class FormAgregarEstablos : Form
    {
        public int UsuarioActualID { get; set; }
        private bool esNuevoRegistro;
        private int? establoIDParaEditar;
        private FormularioPrincipal mainForm;

        public FormAgregarEstablos(int usuarioActualID,  bool esNuevo = true)
        {
            InitializeComponent();
            UsuarioActualID = usuarioActualID;
            this.mainForm = null;
            this.esNuevoRegistro = esNuevo;
        }

        public FormAgregarEstablos(int usuarioID, int establoID)
        {
            InitializeComponent();
            this.UsuarioActualID = usuarioID;
            this.mainForm = mainForm;
            this.establoIDParaEditar = establoID;
            this.esNuevoRegistro = false;
        }

        private void FormAgregarEstablos_Load(object sender, EventArgs e)
        {
            CargarDatos();

            if (!esNuevoRegistro && establoIDParaEditar.HasValue)
            {
                CargarDatosEstablo(establoIDParaEditar.Value);
                guna2ToggleSwitch1.Visible = true;
                labelEditar.Visible = true;
                guna2ToggleSwitch1.Checked = false;

                EstablecerModoEdicion(false); // Bloquea al abrir en edición
            }
            else
            {
                guna2ToggleSwitch1.Visible = false;
                labelEditar.Visible = false;
                EstablecerModoEdicion(true); // Habilita al abrir como nuevo registro
            }


            textCapacidad.KeyPress += textCapacidad_KeyPress;
            textLargo.KeyPress += textDecimal_KeyPress;
            textAncho.KeyPress += textDecimal_KeyPress;
            textAltura.KeyPress += textDecimal_KeyPress;
            textLatitud.KeyPress += textCoordenada_KeyPress;
            textLongitud.KeyPress += textCoordenada_KeyPress;

            textLatitud.Leave += textLatitud_Leave;
            textLongitud.Leave += textLongitud_Leave;
            textNombreEstablo.KeyPress += textNombreEstablo_KeyPress;
        }


        private void CargarDatosEstablo(int establoID)
        {
            using (GestionAnimalesDBEntities db = new GestionAnimalesDBEntities())
            {
                var establo = db.Establo.FirstOrDefault(e => e.EstabloID == establoID);

                if (establo != null)
                {
                    textEstabloID.Text = establo.EstabloID.ToString();
                    textNombreEstablo.Text = establo.NombreEstablo;
                    textCapacidad.Text = establo.Capacidad.ToString();
                    textLargo.Text = establo.Largo.ToString();
                    textAncho.Text = establo.Ancho.ToString();
                    textAltura.Text = establo.Altura.ToString();
                    textLatitud.Text = establo.Latitud?.ToString();
                    textLongitud.Text = establo.Longitud?.ToString();
                    comboBoxEstatus.SelectedItem = establo.Estatus;
                    dateTimePickerFechaCreacion.Value = establo.FechaCreacion ?? DateTime.Today;
                }
                else
                {
                    MessageBox.Show("No se encontró el establo seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        public void CargarDatos()
        {
            // Llenar ComboBox con opciones
            comboBoxEstatus.Items.Add("Activo");
            comboBoxEstatus.Items.Add("Inactivo");
            comboBoxEstatus.Items.Add("Pendiente");

            // Opcional: Seleccionar el primer elemento por defecto
            comboBoxEstatus.SelectedIndex = -1;
        }

        public void LimpiarFormulario()
        {
            textEstabloID.Clear();
            textNombreEstablo.Clear();
            textCapacidad.Clear();
            textLargo.Clear();
            textAncho.Clear();
            textAltura.Clear();
            textLatitud.Clear();
            textLongitud.Clear();
            comboBoxEstatus.SelectedIndex = -1;
            dateTimePickerFechaCreacion.Value = DateTime.Today;
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(textNombreEstablo.Text))
            {
                MessageBox.Show("Ingrese el nombre del establo.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textCapacidad.Text) || !int.TryParse(textCapacidad.Text, out _))
            {
                MessageBox.Show("Ingrese una capacidad válida (número entero).");
                return false;
            }

            if (comboBoxEstatus.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un estatus para el establo.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textLargo.Text) || !decimal.TryParse(textLargo.Text, out _))
            {
                MessageBox.Show("Ingrese un valor numérico válido para el largo.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textAncho.Text) || !decimal.TryParse(textAncho.Text, out _))
            {
                MessageBox.Show("Ingrese un valor numérico válido para el ancho.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textAltura.Text) || !decimal.TryParse(textAltura.Text, out _))
            {
                MessageBox.Show("Ingrese un valor numérico válido para la altura.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textLatitud.Text) || !decimal.TryParse(textLatitud.Text, out _))
            {
                MessageBox.Show("Ingrese una latitud válida.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textLongitud.Text) || !decimal.TryParse(textLongitud.Text, out _))
            {
                MessageBox.Show("Ingrese una longitud válida.");
                return false;
            }

            return true; // Si todo está bien
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                Establo oEstablo = new Establo();

                oEstablo.NombreEstablo = textNombreEstablo.Text.Trim();
                oEstablo.Capacidad = Convert.ToInt32(textCapacidad.Text);
                oEstablo.FechaCreacion = dateTimePickerFechaCreacion.Value.Date;
                oEstablo.Estatus = comboBoxEstatus.SelectedItem?.ToString();
                oEstablo.Largo = Convert.ToDecimal(textLargo.Text);
                oEstablo.Ancho = Convert.ToDecimal(textAncho.Text);
                oEstablo.Altura = Convert.ToDecimal(textAltura.Text);
                oEstablo.FechaRegistro = DateTime.Now;
                oEstablo.UsuarioID = UsuarioActualID;
                oEstablo.Latitud = Convert.ToDecimal(textLatitud.Text);
                oEstablo.Longitud = Convert.ToDecimal(textLongitud.Text);

                EstabloBLL.CrearEstablo(oEstablo);
                MessageBox.Show("Establo creado correctamente");
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ha ocurrido un error al agregar el establo: " + ex.Message, "Mensaje de error");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                Establo oEstablo = new Establo();

                oEstablo.EstabloID = Convert.ToInt32(textEstabloID.Text);
                oEstablo.NombreEstablo = textNombreEstablo.Text.Trim();
                oEstablo.Capacidad = Convert.ToInt32(textCapacidad.Text);
                oEstablo.FechaCreacion = dateTimePickerFechaCreacion.Value.Date;
                oEstablo.Estatus = comboBoxEstatus.SelectedItem?.ToString();
                oEstablo.Largo = Convert.ToDecimal(textLargo.Text);
                oEstablo.Ancho = Convert.ToDecimal(textAncho.Text);
                oEstablo.Altura = Convert.ToDecimal(textAltura.Text);
                oEstablo.FechaRegistro = DateTime.Now;
                oEstablo.UsuarioID = UsuarioActualID;
                oEstablo.Latitud = Convert.ToDecimal(textLatitud.Text);
                oEstablo.Longitud = Convert.ToDecimal(textLongitud.Text);

                EstabloBLL.ActualizarEstablo(oEstablo);
                MessageBox.Show("Establo actualizado correctamente");
                LimpiarFormulario();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ha ocurrido un error al actualizar el establo: " + ex.Message, "Mensaje de error");
            }
        }

        private void EstablecerModoEdicion(bool habilitar)
        {
            // TextBoxes
            textNombreEstablo.Enabled = habilitar;
            textCapacidad.Enabled = habilitar;
            textLargo.Enabled = habilitar;
            textAncho.Enabled = habilitar;
            textAltura.Enabled = habilitar;
            textLatitud.Enabled = habilitar;
            textLongitud.Enabled = habilitar;

            // ComboBox
            comboBoxEstatus.Enabled = habilitar;

            // DatePicker
            dateTimePickerFechaCreacion.Enabled = habilitar;

            // Botones
            btnGuardar.Enabled = habilitar;
            btnActualizar.Enabled = habilitar;
            btnSeleccionar.Enabled = habilitar;
            //btnSeleccionarUbicacion.Enabled = habilitar;

            // Otras interacciones (si usas mapa o controles especiales)
            //mapaControl.Enabled = habilitar;

            // Puedes ocultar también el botón de guardar si deseas:
            //btnGuardar.Visible = habilitar;

        }


        private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
        {
            EstablecerModoEdicion((guna2ToggleSwitch1.Checked));
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
                        DialogResult resultado = MessageBox.Show(
                   "¿Está seguro que desea cancelar la operacion?",
                   "Confirmación",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Question
               );

            if (resultado == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void textCapacidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo dígitos y tecla de control (como retroceso)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Cancela la entrada si no es dígito ni tecla control
            }
        }

        private void textDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Permitir dígitos, tecla de control y solo un punto decimal
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Permitir solo un punto decimal
            if (e.KeyChar == '.' && txt.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void textNombreEstablo_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir letras, tecla de control (backspace), y espacio
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void textLongitud_Leave(object sender, EventArgs e)
        {
            if (decimal.TryParse(textLongitud.Text, out decimal longitud))
            {
                if (longitud < -180 || longitud > 180)
                {
                    MessageBox.Show("La longitud debe estar entre -180 y 180 grados.");
                    textLongitud.Focus();
                }
            }
        }

        private void textLatitud_Leave(object sender, EventArgs e)
        {
            if (decimal.TryParse(textLatitud.Text, out decimal latitud))
            {
                if (latitud < -90 || latitud > 90)
                {
                    MessageBox.Show("La latitud debe estar entre -90 y 90 grados.");
                    textLatitud.Focus();
                }
            }
        }

        private void textCoordenada_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            // Permitir teclas de control como retroceso
            if (char.IsControl(e.KeyChar))
                return;

            // Permitir solo un signo negativo al principio
            if (e.KeyChar == '-' && txt.SelectionStart == 0 && !txt.Text.Contains("-"))
                return;

            // Permitir solo un punto decimal
            if (e.KeyChar == '.' && !txt.Text.Contains("."))
                return;

            // Permitir solo dígitos
            if (char.IsDigit(e.KeyChar))
                return;

            // Si llega aquí, es un carácter inválido
            e.Handled = true;
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            using (var formMapa = new FormSeleccionarUbicacion())
            {
                var result = formMapa.ShowDialog();
                if (result == DialogResult.OK)
                {
                    textLatitud.Text = formMapa.SelectedLatitude.ToString();
                    textLongitud.Text = formMapa.SelectedLongitude.ToString();
                }
            }
        }
    }
}
