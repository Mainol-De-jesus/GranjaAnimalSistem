using BLL;
using DALL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FormAnimales : Form
    {
        private FormularioPrincipal mainForm;
        public int UsuarioActualID { get; set; }
        private bool cargandoDatos = true;
        private string rol { get; set; }

        public FormAnimales(FormularioPrincipal mainForm, int UsuarioID, string rol)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            UsuarioActualID = UsuarioID;
            this.rol = rol;
        }

        private void FormAnimales_Load(object sender, EventArgs e)
        {
            cargandoDatos = true;
            CargarDatos();
            cargandoDatos = false;
            AgregarColumnasIconos();

            btnVerEstadoSalud.Visible = false;

            // Bloquear controles si NO es administrador
            if (rol.ToLower() != "administrador")
            {
                // Ejemplo de controles que podrías bloquear
                btnAgregarNuevoAnimal.Enabled = false;
                btnSalidaAnimal.Enabled = false;
                btnAsignarEstablo.Enabled = false;
                // etc.
            }

            //if (rol.ToLower() != "administrador")
            //{
            //    // Ejemplo de controles que podrías bloquear
            //    btnAgregarNuevoAnimal.Enabled = false;
            //    btnSalidaAnimal.Enabled = false;
            //    btnAsignarEstablo.Enabled = false;
            //    // etc.
            //}
        }


        private void AgregarColumnasIconos()
        {
            // Columna de editar
            DataGridViewImageColumn editarColumna = new DataGridViewImageColumn();
            editarColumna.Name = "Editar";
            editarColumna.HeaderText = "Editar"; // ✅ Mostrar texto
            editarColumna.Image = Properties.Resources.editar;
            editarColumna.Width = 40;
            editarColumna.ImageLayout = DataGridViewImageCellLayout.Zoom;
            editarColumna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridAnimales.Columns.Add(editarColumna);

            DataGridViewButtonColumn btnHistorial = new DataGridViewButtonColumn();
            btnHistorial.HeaderText = "Historial";
            btnHistorial.Text = "🔍";
            btnHistorial.UseColumnTextForButtonValue = true;
            btnHistorial.Name = "btnHistorial";
            btnHistorial.Width = 60;
            dataGridAnimales.Columns.Add(btnHistorial);

            dataGridAnimales.Columns["btnHistorial"].HeaderCell.Style.BackColor = Color.Teal;
            dataGridAnimales.Columns["btnHistorial"].HeaderCell.Style.ForeColor = Color.White;
            dataGridAnimales.Columns["btnHistorial"].HeaderCell.Style.Font = new Font("Arial Black", 10, FontStyle.Bold);

        }


        public void CargarDatos()
        {
            dataGridAnimales.DataSource = AnimalBLL.GetAllAnimales();
            dataGridAnimales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cmbEspecie.DataSource = EspecieBLL.GetAllEspeciesForComboBox();
            cmbEspecie.DisplayMember = "NombreEspecie";
            cmbEspecie.ValueMember = "EspecieID";
            cmbEspecie.SelectedIndex = -1;
            cmbEspecie.DropDownStyle = ComboBoxStyle.DropDownList;

        }


        private void btnAgregarNuevoAnimal_Click_1(object sender, EventArgs e)
        {
            // Mostrar el formulario de registro dentro del panel central
            FormRegistroAnimales formRegistro = new FormRegistroAnimales(UsuarioActualID, this.mainForm);
            formRegistro.ShowDialog();// Permite incrustarlo en un panel
       
        }

        private void btnAsignarEstablo_Click_1(object sender, EventArgs e)
        {
            if (dataGridAnimales.CurrentRow != null && dataGridAnimales.CurrentRow.Cells["ID"].Value != null)
            {
                int animalId = Convert.ToInt32(dataGridAnimales.CurrentRow.Cells["ID"].Value);

                // Usamos el constructor que recibe el ID del animal
                FormAsignacionAnimalesEstablos formSalida = new FormAsignacionAnimalesEstablos(UsuarioActualID, animalId);
                formSalida.ShowDialog();
               
            }
            else
            {
                MessageBox.Show("Seleccione un animal para asignar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalidaAnimal_Click_1(object sender, EventArgs e)
        {
            if (dataGridAnimales.CurrentRow != null && dataGridAnimales.CurrentRow.Cells["ID"].Value != null)
            {
                int animalId = Convert.ToInt32(dataGridAnimales.CurrentRow.Cells["ID"].Value);

                // Usamos el constructor que recibe el ID del animal
                FormSalidaAnimal formSalida = new FormSalidaAnimal(UsuarioActualID, animalId);
                formSalida.ShowDialog();
               
            }
            else
            {
                MessageBox.Show("Seleccione un animal para darle salida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnCrearDiagnostico_Click(object sender, EventArgs e)
        {
            if (dataGridAnimales.CurrentRow != null && dataGridAnimales.CurrentRow.Cells["ID"].Value != null)
            {
                int animalId = Convert.ToInt32(dataGridAnimales.CurrentRow.Cells["ID"].Value);

                // Usamos el constructor que recibe el ID del animal
                FormAgregarDiagnostico formDiagnostico = new FormAgregarDiagnostico(UsuarioActualID, animalId);
                formDiagnostico.ShowDialog();

                FormularioPrincipal mainForm = Application.OpenForms.OfType<FormularioPrincipal>().FirstOrDefault();
            }
            else
            {
                MessageBox.Show("Seleccione un animal para crear el diagnostico.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            int? especieID = cmbEspecie.SelectedIndex >= 0 ? (int?)cmbEspecie.SelectedValue : null;
            int? razaID = cmbRaza.SelectedIndex >= 0 ? (int?)cmbRaza.SelectedValue : null;
            string idAnimal = txtID.Text.Trim();

            var resultados = AnimalBLL.BuscarAvanzado(idAnimal, especieID, razaID);
            dataGridAnimales.DataSource = resultados;
            dataGridAnimales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void cmbEspecie_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargandoDatos) return; // Evita que se ejecute durante la carga

            if (cmbEspecie.SelectedValue != null && int.TryParse(cmbEspecie.SelectedValue.ToString(), out int idEspecieSeleccionada))
            {
                var razasFiltradas = RazaBLL.GetRazasByEspecie(idEspecieSeleccionada);
                cmbRaza.DataSource = razasFiltradas;
                cmbRaza.DisplayMember = "NombreRaza";
                cmbRaza.ValueMember = "RazaID";
                cmbRaza.SelectedIndex = -1;
                cmbRaza.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            else
            {
                cmbRaza.DataSource = null; // Limpia si no es válida
            }
        }

        private void dataGridAnimales_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica si es la columna de "Editar"
            if (dataGridAnimales.Columns[e.ColumnIndex].Name == "Editar" && e.RowIndex >= 0)
            {
                int animalID = Convert.ToInt32(dataGridAnimales.Rows[e.RowIndex].Cells["ID"].Value);

                // Abrir el formulario en modo edición
                FormRegistroAnimales formEdicion = new FormRegistroAnimales(UsuarioActualID, animalID, true); // true = modo edición
                formEdicion.ShowDialog();
             
            }

            if (e.RowIndex >= 0 && dataGridAnimales.Columns[e.ColumnIndex].Name == "btnHistorial")
            {
                int animalId = Convert.ToInt32(dataGridAnimales.Rows[e.RowIndex].Cells["ID"].Value);
                var frmHistorial = new ReportesApp.ReporteHistorialClinicoAnimal(animalId);
                frmHistorial.ShowDialog();
            }
        }

        private void btnAplicarVacuna_Click(object sender, EventArgs e)
        {
            if (dataGridAnimales.CurrentRow != null)
            {
                int animalID = Convert.ToInt32(dataGridAnimales.CurrentRow.Cells["ID"].Value);

                FormAplicarVacuna frmAplicar = new FormAplicarVacuna(UsuarioActualID, 0, this); // Inicializa detalleID en 0
                frmAplicar.AnimalID = animalID.ToString();
                frmAplicar.ShowDialog();
            }
            else
            {
                MessageBox.Show("Por favor seleccione un animal.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnVerEstadoSalud_Click(object sender, EventArgs e)
        {
            List<int> listaAnimalID = new List<int>();

            if (dataGridAnimales.SelectedRows.Count > 0)
            {
                // Si selecciona filas específicas → solo esos
                foreach (DataGridViewRow row in dataGridAnimales.SelectedRows)
                {
                    if (row.Cells["ID"].Value != null)
                    {
                        listaAnimalID.Add(Convert.ToInt32(row.Cells["ID"].Value));
                    }
                }
            }
            else
            {
                // Si NO selecciona ninguna → tomar todos los animales del DataGridView
                foreach (DataGridViewRow row in dataGridAnimales.Rows)
                {
                    if (row.Cells["ID"].Value != null)
                    {
                        listaAnimalID.Add(Convert.ToInt32(row.Cells["ID"].Value));
                    }
                }
            }

            // Abrimos el formulario EstadoSaludForm pasándole la lista de AnimalID
            EstadoSaludForm estadoSaludForm = new EstadoSaludForm(listaAnimalID);
            estadoSaludForm.ShowDialog();
        }
    }
}
