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
    public partial class FormAsignarEmpleadoEstablo: Form
    {
        public int UsuarioActualID { get; set; }
        private int empleadoID;

        // Variables para el arrastre del formulario
        private bool isDragging = false;
        private Point lastCursorPos;
        public FormAsignarEmpleadoEstablo(int UsuarioID, int empleadoID)
        {
            InitializeComponent();

            UsuarioActualID = UsuarioID;
            this.empleadoID = empleadoID;
            // Esto es crucial para que el código de arrastre funcione.
            this.MouseDown += FormAsignarEmpleadoEstablo_MouseDown;
            this.MouseMove += FormAsignarEmpleadoEstablo_MouseMove;
            this.MouseUp += FormAsignarEmpleadoEstablo_MouseUp;
        }


        public void CargarDatos()
        {
            try
            {
               
                comboBoxEstatus.Items.Clear();
                comboBoxEstatus.Items.Add("Activo");
                comboBoxEstatus.Items.Add("Inactivo");
                comboBoxEstatus.Items.Add("Pendiente");
                comboBoxEstatus.DropDownStyle = ComboBoxStyle.DropDownList;

                comboBoxEstablo.DisplayMember = "NOMBRE";
                comboBoxEstablo.ValueMember = "ID";
                comboBoxEstablo.DataSource = EstabloBLL.GetAllListaEstablos();
                comboBoxEstablo.DropDownStyle = ComboBoxStyle.DropDownList;

            }
            catch (Exception e)
            {
                MessageBox.Show("Ha ocurrido un error" + e.Message);
            }
        }

        private void FormAsignarEmpleadoEstablo_Load(object sender, EventArgs e)
        {
            CargarDatos();
            textBoxIDEmpleado.Text = empleadoID.ToString();
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {

            try
            {
                AsignacionEstabloEmpleados oAsignacion = new AsignacionEstabloEmpleados();

                // Si el ID está vacío, se crea una nueva asignación
                if (string.IsNullOrEmpty(textBoxAsignacionID.Text))
                {
                    oAsignacion.EmpleadoID = Convert.ToInt32(textBoxIDEmpleado.Text);
                    oAsignacion.EstabloID = Convert.ToInt32(comboBoxEstablo.SelectedValue);
                    oAsignacion.Estatus = comboBoxEstablo.SelectedItem.ToString();
                    oAsignacion.UsuarioID = UsuarioActualID;
                    oAsignacion.FechaRegistroAsignacion = DateTime.Now;
                    oAsignacion.FechaInicio = DateTimePickerFechaInicio.Value;
                    AsignacionEmpleadoEstabloBLL.CrearAsignacion(oAsignacion);
                }
                else
                {
                    oAsignacion.AsignacionEmpleadoID = Convert.ToInt32(textBoxAsignacionID.Text);
                    oAsignacion.EmpleadoID = Convert.ToInt32(textBoxIDEmpleado.Text);
                    oAsignacion.EstabloID = Convert.ToInt32(comboBoxEstablo.SelectedValue);
                    oAsignacion.Estatus = comboBoxEstablo.SelectedItem.ToString();
                    oAsignacion.UsuarioID = UsuarioActualID;
                    oAsignacion.FechaRegistroAsignacion = DateTime.Now;
                    oAsignacion.FechaInicio = DateTimePickerFechaInicio.Value;
                    AsignacionEmpleadoEstabloBLL.ActualizarAsignacion(oAsignacion);
                }

                MessageBox.Show("Registro guardado correctamente");
                CargarDatos();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex) // Captura el error exacto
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
                //MessageBox.Show($"Ha ocurrido un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormAsignarEmpleadoEstablo_MouseDown(object sender, MouseEventArgs e)
        {
            // Si el botón izquierdo del ratón fue presionado
            if (e.Button == MouseButtons.Left)
            {
                // Activa el modo de arrastre
                isDragging = true;
                // Guarda la posición actual del cursor dentro del formulario
                lastCursorPos = new Point(e.X, e.Y);
            }
        }

        private void FormAsignarEmpleadoEstablo_MouseMove(object sender, MouseEventArgs e)
        {
            // Si el arrastre está activo
            if (isDragging)
            {
                // Calcula el desplazamiento del ratón desde la última posición guardada
                int deltaX = e.X - lastCursorPos.X;
                int deltaY = e.Y - lastCursorPos.Y;

                // Mueve el formulario la misma cantidad que se movió el ratón
                this.Left += deltaX;
                this.Top += deltaY;
            }
        }

        private void FormAsignarEmpleadoEstablo_MouseUp(object sender, MouseEventArgs e)
        {
            // Desactiva el modo de arrastre cuando el botón del ratón se suelta
            isDragging = false;
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            // Confirmación opcional
            var resultado = MessageBox.Show("¿Estás seguro de que deseas cancelar esta operación?",
                                             "Confirmar Cancelación",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                this.Close(); // Cierra el formulario actual
            }
        }
    }
}
