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
using static System.Net.Mime.MediaTypeNames;

namespace GranjaAnimalSistem
{
    public partial class FormRoles: Form
    {

        Rol oRol = new Rol();
        public FormRoles()
        {
            InitializeComponent();
        }

        private void FormRoles_Load(object sender, EventArgs e)
        {
            CargarDatos();
            //AgregarColumnasIconos();
            EstilizarDataGridView();
        }

        public void CargarDatos()
        {
            using (GestionAnimalesDBEntities db = new GestionAnimalesDBEntities())
            {
                dataGridViewRoles.DataSource = RolBLL.GetAllRoles();
            }

        }
        //private void AgregarColumnasIconos()
        //{
        //    // Columna de editar
        //    DataGridViewImageColumn editarColumna = new DataGridViewImageColumn();
        //    editarColumna.Name = "Eliminar";
        //    editarColumna.HeaderText = "Eliminar"; // ✅ Mostrar texto
        //    editarColumna.Image = Properties.Resources.borrar;
        //    editarColumna.Width = 40;
        //    editarColumna.ImageLayout = DataGridViewImageCellLayout.Zoom;
        //    editarColumna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        //    dataGridViewRoles.Columns.Add(editarColumna);
        //}


        private void EstilizarDataGridView()
        {
            var dgv = dataGridViewRoles;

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
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(127, 191, 155);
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

        private void btnGuardarRol_Click_2(object sender, EventArgs e)
        {
            try
            {
                // Validaciones de campos obligatorios
                if (string.IsNullOrWhiteSpace(textNombreRol.Text) || string.IsNullOrWhiteSpace(textDescripcionRol.Text))
                {
                    MessageBox.Show("Debe completar todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(textID.Text))
                {
                    oRol.Nombre = textNombreRol.Text.Trim();
                    oRol.Descripcion = textDescripcionRol.Text.Trim();
                    RolBLL.Crear(oRol);
                }
                else
                {
                    oRol.RolID = Convert.ToInt32(textID.Text);
                    oRol.Nombre = textNombreRol.Text.Trim();
                    oRol.Descripcion = textDescripcionRol.Text.Trim();
                    RolBLL.Actualizar(oRol);
                }

                MessageBox.Show("Registro guardado correctamente", "Confirmación");
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ha ocurrido un error al agregar el Rol\n" + ex.Message, "Mensaje de error");
            }
        }


        private void dataGridViewRoles_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridViewRoles.CurrentRow != null)
            {
                textID.Text = dataGridViewRoles.CurrentRow.Cells["RolID"].Value?.ToString();
                textNombreRol.Text = dataGridViewRoles.CurrentRow.Cells["Nombre"].Value?.ToString();
                textDescripcionRol.Text = dataGridViewRoles.CurrentRow.Cells["Descripcion"].Value?.ToString();
            }
        }

        private void textNombreRol_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void textDescripcionRol_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
               !char.IsLetterOrDigit(e.KeyChar) &&
               e.KeyChar != ' ' &&
               e.KeyChar != '.' &&
               e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }
    }
}
