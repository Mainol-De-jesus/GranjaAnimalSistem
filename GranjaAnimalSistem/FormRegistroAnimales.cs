using BLL;
using DALL.Models;
using iTextSharp.text.pdf;
using iTextSharp.text;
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
    public partial class FormRegistroAnimales: Form
    {
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        private FormularioPrincipal mainForm;
       
        private int? animalID = null;
        private bool esModoEdicion = false;
        public int UsuarioActualID { get; set; }
        public FormRegistroAnimales(int usuarioID,  FormularioPrincipal mainForm )
        {
            InitializeComponent();
            this.mainForm = mainForm;
            UsuarioActualID = usuarioID;
        }

        public FormRegistroAnimales(int usuarioID, int animalIdEditar, bool modoEdicion)
        {
            InitializeComponent();
            UsuarioActualID = usuarioID;
            animalID = animalIdEditar;
            esModoEdicion = modoEdicion;
        }

        private void FormRegistroAnimales_Load(object sender, EventArgs e)
        {
            CargarDatos();
            if (esModoEdicion && animalID.HasValue)
            {
                CargarDatosAnimal(animalID.Value);
                labelEditar.Visible = true;
                toggleEditar.Visible = true;
                BloquearCampos(true); // Empieza bloqueado
                toggleEditar.Checked = false; // Asegúrate que empiece desactivado
            }
            else
            {
                toggleEditar.Visible = false;
                labelEditar.Visible= false;
            }
        }


        private void BloquearCampos(bool bloquear)
        {
            textNombreAnimal.Enabled = bloquear;
            comboBoxEspecie.Enabled = !bloquear;
            comboBoxRaza.Enabled = !bloquear;
            comboBoxProcedencia.Enabled = !bloquear;
            comboBoxSexo.Enabled = !bloquear;
            textPesoAnimal.Enabled = bloquear;

            btnGuardar.Enabled = !bloquear; // Solo puedes guardar si puedes editar
        }



        private void CargarDatosAnimal(int id)
        {
            var animal = AnimalBLL.GetAnimalByID(id); // Asume que tienes este método

            if (animal != null)
            { 
                textAnimalID.Text = animal.AnimalID.ToString();
                textNombreAnimal.Text = animal.NombreAnimal;
                comboBoxEspecie.SelectedValue = animal.EspecieID;
                comboBoxRaza.SelectedValue = animal.RazaID;
                comboBoxProcedencia.SelectedValue = animal.ProcedenciaID;
                comboBoxSexo.SelectedItem = animal.Sexo;
                textPesoAnimal.Text = animal.Peso.ToString();
                // Otros campos si tienes
            }
        }



        public void CargarDatos()
        {
            try
            {
                comboBoxEspecie.DisplayMember = "NombreEspecie";
                comboBoxEspecie.ValueMember = "EspecieID";
                comboBoxEspecie.DataSource = EspecieBLL.GetAllEspeciesForComboBox();
                comboBoxEspecie.SelectedIndex = -1;
                comboBoxEspecie.DropDownStyle = ComboBoxStyle.DropDownList;

                comboBoxProcedencia.DisplayMember = "NombreProcedencia";
                comboBoxProcedencia.ValueMember = "ProcedenciaID";
                comboBoxProcedencia.DataSource = ProcedenciaAnimalBLL.GetAllProcedencia();
                comboBoxProcedencia.SelectedIndex = -1;
                comboBoxProcedencia.DropDownStyle = ComboBoxStyle.DropDownList;

                comboBoxSexo.Items.Add("H");
                comboBoxSexo.Items.Add("M");
                comboBoxSexo.SelectedIndex = -1;
                comboBoxSexo.DropDownStyle = ComboBoxStyle.DropDownList; // Evita que el usuario escriba manualmente

            }
            catch (Exception e)
            {
                MessageBox.Show("Ha ocurrido un error" + e.Message);
            }
        }

        private void comboBoxEspecie_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxEspecie.SelectedValue is int idEspecieSeleccionada)
            {
                // Obtener las razas filtradas
                var razasFiltradas = RazaBLL.GetRazasByEspecie(idEspecieSeleccionada);

                // Actualizar ComboBoxRaza con las razas filtradas
                comboBoxRaza.DataSource = razasFiltradas;
                comboBoxRaza.DisplayMember = "NombreRaza"; // Mostrar el nombre de la raza
                comboBoxRaza.ValueMember = "RazaID"; // Establecer el ID de la raza
                comboBoxRaza.SelectedIndex = -1; // Dejar vacío por defecto
                comboBoxRaza.DropDownStyle = ComboBoxStyle.DropDownList;
            }


        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos())
                    return;

                Animal oAnimal = new Animal
                {
                    NombreAnimal = textNombreAnimal.Text.Trim(),
                    Sexo = comboBoxSexo.SelectedItem?.ToString(),
                    Peso = decimal.Parse(textPesoAnimal.Text),
                    ProcedenciaID = Convert.ToInt16(comboBoxProcedencia.SelectedValue),
                    RazaID = Convert.ToInt16(comboBoxRaza.SelectedValue),
                    EspecieID = Convert.ToInt16(comboBoxEspecie.SelectedValue),
                    FechaRegistro = DateTime.Now,
                    Estado = "Activo",
                    UsuarioID = UsuarioActualID
                };

                // Guardar animal y obtener el ID generado
                int nuevoAnimalID = AnimalBLL.CrearAnimal(oAnimal);

                MessageBox.Show("Animal registrado correctamente. Ahora debe asignarlo a un establo.", "Asignación Obligatoria", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Abrir el formulario de asignación de establos
                FormAsignacionAnimalesEstablos formAsignacion = new FormAsignacionAnimalesEstablos(UsuarioActualID, nuevoAnimalID);
                formAsignacion.ShowDialog(); // Mostrar como diálogo para obligar al usuario

                // Después de cerrar la asignación
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el animal:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toggleEditar_CheckedChanged(object sender, EventArgs e)
        {
            if (toggleEditar.Checked)
                MessageBox.Show("Ahora puedes editar los campos.", "Edición activada", MessageBoxButtons.OK, MessageBoxIcon.Information);

            BloquearCampos(!toggleEditar.Checked);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textAnimalID.Text))
                {
                    MessageBox.Show("Debe seleccionar un animal para actualizar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!ValidarCampos())
                    return;

                Animal oAnimal = new Animal
                {
                    AnimalID = Convert.ToInt16(textAnimalID.Text),
                    NombreAnimal = textNombreAnimal.Text.Trim(),
                    Sexo = comboBoxSexo.SelectedItem?.ToString(),
                    Peso = decimal.Parse(textPesoAnimal.Text),
                    ProcedenciaID = Convert.ToInt16(comboBoxProcedencia.SelectedValue),
                    RazaID = Convert.ToInt16(comboBoxRaza.SelectedValue),
                    EspecieID = Convert.ToInt16(comboBoxEspecie.SelectedValue),
                    FechaRegistro = DateTime.Now,
                    Estado = "Activo",
                    UsuarioID = UsuarioActualID
                };

                AnimalBLL.ActualizarAnimal(oAnimal);

                MessageBox.Show("Animal actualizado correctamente.");
                CargarDatos();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el animal:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Validación de Campos
        private bool ValidarCampos()
        {
            // Validar NombreAnimal
            if (string.IsNullOrWhiteSpace(textNombreAnimal.Text))
            {
                var confirmacion = MessageBox.Show(
                    "El campo 'Nombre del Animal' está vacío.\n¿Desea guardar el registro sin nombre?",
                    "Advertencia",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmacion != DialogResult.Yes)
                    return false;
            }

            if (comboBoxSexo.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar el sexo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(textPesoAnimal.Text, out decimal peso) || peso <= 0 || peso > 999.99m)
            {
                MessageBox.Show("Ingrese un peso válido (máx. 999.99).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (comboBoxProcedencia.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar la procedencia.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (comboBoxEspecie.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una especie.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (comboBoxRaza.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una raza.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // Limpiar Campos
        private void LimpiarFormulario()
        {
            textAnimalID.Clear();
            textNombreAnimal.Clear();
            textPesoAnimal.Clear();
            comboBoxSexo.SelectedIndex = -1;
            comboBoxProcedencia.SelectedIndex = -1;
            comboBoxEspecie.SelectedIndex = -1;
            comboBoxRaza.DataSource = null;
            comboBoxRaza.Items.Clear();
        }

        private void textNombreAnimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void textPesoAnimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Evitar más de un punto decimal
            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains('.'))
            {
                e.Handled = true;
            }
        }
    }
 
}
