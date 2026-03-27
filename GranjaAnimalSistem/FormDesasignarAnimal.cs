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

    public partial class FormDesasignarAnimal : Form
    {
        private GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private int asignacionID;
        private int usuarioID;
        public FormDesasignarAnimal(int asignacionID, int usuarioID)
        {
            InitializeComponent();
            this.asignacionID = asignacionID;
            this.usuarioID = usuarioID;

            txtAsignacionEmpleadoID.Text = asignacionID.ToString();
            dtpFechaDesasignacion.Value = DateTime.Now;

            // Cargar motivos desde base de datos si tienes tabla de catálogo
            List<string> motivosDesasignacion = new List<string>
                {
                         "01 Traslado a otro establo" ,
                        "02 Venta o transferencia del animal" ,
                         "03 Enfermedad o cuarentena" ,
                        "04 Muerte del animal" ,
                        "05 Reasignación por reorganización interna" ,
                         "06 Reproducción o aislamiento" ,
                        "07 Retiro definitivo del inventario" ,
                        "08 Error en la asignación anterior" 
                };

            cboMotivo.DataSource = motivosDesasignacion;
            cboMotivo.SelectedIndex = -1; // Para que no aparezca ninguno seleccionado
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cboMotivo.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, seleccione un motivo de desasignación.", "Motivo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirmación antes de guardar
            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro que desea desasignar esta asignación?",
                "Confirmar desasignación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion != DialogResult.Yes)
            {
                return; // El usuario canceló la acción
            }

            // Continuar con la desasignación
            var desasignacion = new DesasignacionEstabloAnimal
            {
                AsignacionAnimalID = asignacionID,
                UsuarioID = usuarioID,
                FechaDesasignacion = dtpFechaDesasignacion.Value,
                Motivo = cboMotivo.Text
            };

            db.DesasignacionEstabloAnimal.Add(desasignacion);

            var asignacion = db.AsignacionEstabloAnimal.Find(asignacionID);
            if (asignacion != null)
            {
                asignacion.Estado = "Inactivo";
            }

            db.SaveChanges();
            MessageBox.Show("Empleado desasignado correctamente.");
            this.Close();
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
