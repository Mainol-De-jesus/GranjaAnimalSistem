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
    public partial class FormDesasignarEmpleado : Form
    {
        private GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private int asignacionID;
        private int usuarioID;
        public FormDesasignarEmpleado(int asignacionID, int usuarioID)
        {
            InitializeComponent();
            this.asignacionID = asignacionID;
            this.usuarioID = usuarioID;

            txtAsignacionEmpleadoID.Text = asignacionID.ToString();
            dtpFechaDesasignacion.Value = DateTime.Now;

            // Cargar motivos desde base de datos si tienes tabla de catálogo
            List<string> motivosDesasignacion = new List<string>
                {
                    "01 - Cambio de establo",
                    "02 - Finalización de contrato",
                    "03 - Cambio de funciones o departamento",
                    "04 - Rotación de personal",
                    "05 - Permiso prolongado o ausencia justificada",
                    "06 - Vacaciones",
                    "07 - Licencia médica",
                    "08 - Sanción disciplinaria",
                    "09 - Renuncia voluntaria",
                    "10 - Despido o terminación laboral",
                    "11 - Reducción temporal de personal",
                    "12 - Reasignación por necesidades operativas",
                    "13 - Reubicación por motivos personales",
                    "14 - Reestructuración de la empresa",
                    "15 - Error en la asignación anterior"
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
            var desasignacion = new DesasignacionEstabloEmpleados
            {
                AsignacionEmpleadoID = asignacionID,
                UsuarioID = usuarioID,
                FechaDesasignacion = dtpFechaDesasignacion.Value,
                Motivo = cboMotivo.Text
            };

            db.DesasignacionEstabloEmpleados.Add(desasignacion);

            var asignacion = db.AsignacionEstabloEmpleados.Find(asignacionID);
            if (asignacion != null)
            {
                asignacion.Estatus = "Inactivo";
            }

            db.SaveChanges();
            MessageBox.Show("Empleado desasignado correctamente.");
            this.Close();
        }
    }
}
