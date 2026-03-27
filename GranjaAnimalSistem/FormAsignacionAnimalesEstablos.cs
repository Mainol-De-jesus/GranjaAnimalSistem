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
    public partial class FormAsignacionAnimalesEstablos: Form
    {
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public int UsuarioActualID { get; set; }
        private int animalID;
        public FormAsignacionAnimalesEstablos(int UsuarioID, int animalID)
        {
            InitializeComponent();
            UsuarioActualID = UsuarioID;
            this.animalID = animalID;
            textBoxAnimalID.Text = animalID.ToString();
        }

        private void FormAsignacionAnimalesEstablos_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }


        public void CargarDatos()
        {
            try
            {
                comboBoxEstablo.DisplayMember = "NOMBRE";
                comboBoxEstablo.ValueMember = "ID";
                comboBoxEstablo.DataSource = EstabloBLL.GetAllListaEstablos();


                /* comboBoxCualquiera.DropDownStyle = ComboBoxStyle.DropDownList;*/ // Evita que el usuario escriba manualmente
            }
            catch (Exception e)
            {
                MessageBox.Show("Ha ocurrido un error" + e.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBoxAsignacionID.Text))
                {
                    int animalID = Convert.ToInt32(textBoxAnimalID.Text);
                    int establoID = Convert.ToInt32(comboBoxEstablo.SelectedValue);

                    using (var db = new GestionAnimalesDBEntities())
                    {
                        var establo = db.Establo.SingleOrDefault(est => est.EstabloID == establoID);


                        if (establo == null)
                        {
                            MessageBox.Show("Establo no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if ((establo.CantidadActual ?? 0) >= establo.Capacidad)
                        {
                            MessageBox.Show("Este establo ya ha alcanzado su capacidad máxima.", "Sin espacio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        AsignacionEstabloAnimal oAsignacion = new AsignacionEstabloAnimal
                        {
                            AnimalID = animalID,
                            EstabloID = establoID,
                            UsuarioID = UsuarioActualID,
                            FechaRegistroAsignacion = DateTime.Now,
                            FechaInicio = DateTimePickerFechaInicio.Value,
                            Estado = "Activo"
                        };

                        db.AsignacionEstabloAnimal.Add(oAsignacion);

                        // ✅ Actualizar columna correcta
                        establo.CantidadActual = (establo.CantidadActual ?? 0) + 1;

                        db.SaveChanges();
                    }


                    MessageBox.Show("Registro guardado correctamente.");
                    this.Close();
                    CargarDatos();
                }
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
        }

        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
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
