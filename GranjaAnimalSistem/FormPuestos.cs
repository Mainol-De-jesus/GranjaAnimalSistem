using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DALL;
using DALL.Models;
using System.Data.Entity;


namespace GranjaAnimalSistem
{
    public partial class FormPuestos: Form
    {
        Puestos oPuestos = new Puestos();
        public FormPuestos()
        {
            InitializeComponent();
        }

        private void FormPuestos_Load(object sender, EventArgs e)
        {
            CargarDatos();

        }

        public void CargarDatos()
        {
            using (GestionAnimalesDBEntities db = new GestionAnimalesDBEntities())
            {
                dataGridViewPuestos.DataSource = PuestosBLL.GetAllPuestos();
            }
            EstilizarDataGridView();


        }

        private void EstilizarDataGridView()
        {
            var dgv = dataGridViewPuestos;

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

        private void btnGuardarPuesto_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones de campos obligatorios
                if (string.IsNullOrWhiteSpace(textNombrePuesto.Text))
                {
                    MessageBox.Show("El campo 'Nombre del Puesto' es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textDescripcionPuesto.Text))
                {
                    MessageBox.Show("El campo 'Descripción' es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validación de longitud (opcional)
                if (textNombrePuesto.Text.Length > 100)
                {
                    MessageBox.Show("El 'Nombre del Puesto' no puede exceder los 100 caracteres.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (textDescripcionPuesto.Text.Length > 200)
                {
                    MessageBox.Show("La 'Descripción' no puede exceder los 200 caracteres.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Crear objeto puesto
                Puestos oPuestos = new Puestos();

                bool esNuevo = string.IsNullOrWhiteSpace(textID.Text);

                oPuestos.NombrePuesto = textNombrePuesto.Text.Trim();
                oPuestos.Descripción = textDescripcionPuesto.Text.Trim();

                if (esNuevo)
                {
                    PuestosBLL.Crear(oPuestos);
                }
                else
                {
                    oPuestos.PuestoID = Convert.ToInt32(textID.Text);
                    PuestosBLL.Actualizar(oPuestos);
                }

                MessageBox.Show("Registro guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarDatos();
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                if (ex.InnerException != null)
                    error += "\n" + ex.InnerException.Message;
                if (ex.InnerException?.InnerException != null)
                    error += "\n" + ex.InnerException.InnerException.Message;

                MessageBox.Show("Ha ocurrido un error al agregar el puesto:\n" + error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            textID.Clear();
            textNombrePuesto.Clear();
            textDescripcionPuesto.Clear();
        }

        private void dataGridViewPuestos_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            textID.Text = dataGridViewPuestos.CurrentRow.Cells[0].Value.ToString();
            textNombrePuesto.Text = dataGridViewPuestos.CurrentRow.Cells[1].Value.ToString();
            textDescripcionPuesto.Text = dataGridViewPuestos.CurrentRow.Cells[2].Value.ToString();
        }

        private void guna2GroupBox2_Click(object sender, EventArgs e)
        {

        }

        private void textNombrePuesto_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo letras, espacios y teclas de control (backspace, delete, etc.)
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void textDescripcionPuesto_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir letras, números, espacios, puntos, comas y teclas de control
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
