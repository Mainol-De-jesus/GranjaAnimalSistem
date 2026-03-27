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
    public partial class FormAsignacionesEmpleados : Form
    {
        public int usuarioActualID {  get; set; }
        public FormAsignacionesEmpleados(int usuarioActualID)
        {
            InitializeComponent();
            this.usuarioActualID = usuarioActualID;
        }


        private void FormAsignacionesEmpleados_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }



        private void EstilizarDataGridView()
        {
            var dgv = dataGridViewAsignaciones;

            // ✔ Estilo alternado (filas de diferente color)
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 255);

            // ✔ Eliminar el borde izquierdo (cabecera de fila)
            dgv.RowHeadersVisible = false;

            // ✔ Autoajuste de columnas al ancho del control
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ✔ Activar scroll horizontal y vertical
            dgv.ScrollBars = ScrollBars.Both;

            // ✔ Fuente moderna y limpia
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // ✔ Altura cómoda para cada fila
            dgv.RowTemplate.Height = 40;

            // Colores base
            dgv.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(245, 245, 255);
            dgv.ThemeStyle.BackColor = Color.White;
            dgv.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            dgv.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgv.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(33, 37, 41);
            dgv.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(100, 88, 255);
            dgv.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;

            // Cabecera
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 40;
            dgv.EnableHeadersVisualStyles = false;

            // Bordes y líneas
            // ✔ Bordes suaves
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.BorderStyle = BorderStyle.None;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // General
            dgv.RowTemplate.Height = 40;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Fuente
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // ✔ Selección completa de fila
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // ✔ Desactivar edición directa si es necesario
            dgv.ReadOnly = true;
        }


        public void CargarDatos()
        {
            try
            {
                dataGridViewAsignaciones.DataSource = AsignacionEmpleadoEstabloBLL.GetAsignaciones();

                EstilizarDataGridView();
                /* comboBoxCualquiera.DropDownStyle = ComboBoxStyle.DropDownList;*/ // Evita que el usuario escriba manualmente
            }
            catch (Exception e)
            {
                MessageBox.Show("Ha ocurrido un error" + e.Message);
            }
        }

        private void btnDesasignar_Click(object sender, EventArgs e)
        {
            int idSeleccionado = (int)dataGridViewAsignaciones.CurrentRow.Cells["ID"].Value;
            var formulario = new FormDesasignarEmpleado(idSeleccionado, usuarioActualID);
            formulario.ShowDialog();

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtBuscarEmpleado.Text.Trim(), out int empleadoID))
            {
                var resultados = AsignacionEmpleadoEstabloBLL.BuscarAsignacionesPorEmpleadoID(empleadoID);

                if (resultados is List<object> lista && lista.Count > 0)
                {
                    dataGridViewAsignaciones.DataSource = resultados;
                }
                else
                {
                    MessageBox.Show("No se encontraron asignaciones para el ID ingresado.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridViewAsignaciones.DataSource = null;
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un ID válido (solo números).", "Entrada no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
