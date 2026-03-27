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
    public partial class FormAplicarTratamiento : Form
    {
        public int UsuarioActualID { get; set; }
        public int DetalleID { get; set; }
        public string Dosis { get; set; }
        public string Medida { get; set; }
        public FormAplicarTratamiento(int UsuarioID, int detalleID, string dosis, string medida)
        {
            InitializeComponent();
            UsuarioActualID = UsuarioID;
            DetalleID = detalleID;
            Dosis = dosis;
            Medida = medida;
        }

        private void FormAplicarTratamiento_Load(object sender, EventArgs e)
        {
            txtDetalleID.Text = DetalleID.ToString();
            txtDosisAplicada.Text = Dosis;
            CargarMedidas();

            // Selecciona la medida correspondiente
            int index = cbxMedida.Items.IndexOf(Medida);
            if (index >= 0)
                cbxMedida.SelectedIndex = index;
            else
                cbxMedida.SelectedIndex = 0; // Por defecto si no está
        }

        private void CargarMedidas()
        {
            cbxMedida.Items.Clear();
            cbxMedida.Items.AddRange(new string[] { "mg", "ml", "g", "UI", "cc" });
            cbxMedida.SelectedIndex = 0;
        }

        private void btnGuardarAplicacion_Click(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtDosisAplicada.Text))
            {
                MessageBox.Show("Debe ingresar la dosis aplicada.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro que desea guardar esta aplicación del tratamiento?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.No)
                return;

            var nueva = new AplicacionTratamiento
            {
                DetalleTratamientoID = DetalleID,
                FechaAplicacion = dtpFechaAplicacion.Value,
                DosisAplicada = txtDosisAplicada.Text,
                Medida = cbxMedida.Text,
                Observaciones = txtObservaciones.Text,
                UsuarioID = UsuarioActualID
            };

            try
            {
                AplicarTratamientoBLL.GuardarAplicacion(nueva);
                MessageBox.Show("Aplicación registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la aplicación:\n" + ex.InnerException?.Message ?? ex.Message,
                  "Error",
                  MessageBoxButtons.OK,
                  MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtDosisAplicada.Clear();
            txtObservaciones.Clear();
            cbxMedida.SelectedIndex = 0;
            dtpFechaAplicacion.Value = DateTime.Now;
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            // Preguntar si realmente desea cancelar
            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro que desea cancelar la aplicación del tratamiento?",
                "Cancelar Operación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.Yes)
            {
                this.Close();  // Cierra el formulario
            }
        }
    }
}
