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
    public partial class FormUbicacionFisica : Form
    {
        public FormUbicacionFisica()
        {
            InitializeComponent();
        }
        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        
        private void FormUbicacionFisica_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            cbAlmacen.DataSource = db.Almacen.ToList();
            cbAlmacen.DisplayMember = "Nombre";
            cbAlmacen.ValueMember = "AlmacenID";
            cbAlmacen.SelectedIndex = -1;

            cbArticulo.DataSource = db.Articulo.ToList();
            cbArticulo.DisplayMember = "Nombre";
            cbArticulo.ValueMember = "ArticuloID";
            cbArticulo.SelectedIndex = -1;


            // Cargar DataGridView solo con columnas de UbicacionFisica
            var lista = db.UbicacionFisica
                          .Select(u => new
                          {
                              u.UbicacionID,
                              u.AlmacenID,
                              u.ArticuloID,
                              u.Zona,
                              u.Pasillo,
                              u.Estanteria,
                              u.Nivel,
                              u.Celda,
                              u.Descripcion
                          })
                          .ToList();

            dataGridUbicaciones.DataSource = lista;
        }

      
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUbicacionID.Text))
            {
                MessageBox.Show("Seleccione una ubicación para actualizar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbAlmacen.SelectedIndex == -1 || cbArticulo.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtZona.Text) ||
                string.IsNullOrWhiteSpace(txtPasillo.Text) ||
                string.IsNullOrWhiteSpace(txtEstanteria.Text) ||
                string.IsNullOrWhiteSpace(txtNivel.Text) ||
                string.IsNullOrWhiteSpace(txtCelda.Text))
            {
                MessageBox.Show("Complete todos los campos obligatorios antes de actualizar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacion = MessageBox.Show("¿Desea actualizar esta ubicación física?", "Confirmar actualización", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacion != DialogResult.Yes) return;

            int id = Convert.ToInt32(txtUbicacionID.Text);
            var ubicacion = db.UbicacionFisica.Find(id);

            if (ubicacion != null)
            {
                ubicacion.AlmacenID = Convert.ToInt32(cbAlmacen.SelectedValue);
                ubicacion.ArticuloID = Convert.ToInt32(cbArticulo.SelectedValue);
                ubicacion.Zona = txtZona.Text;
                ubicacion.Pasillo = txtPasillo.Text;
                ubicacion.Estanteria = txtEstanteria.Text;
                ubicacion.Nivel = txtNivel.Text;
                ubicacion.Celda = txtCelda.Text;
                ubicacion.Descripcion = txtDescripcion.Text;

                db.SaveChanges();
                MessageBox.Show("Ubicación actualizada correctamente.");
                CargarDatos();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("No se encontró la ubicación seleccionada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtUbicacionID.Clear();
            txtZona.Clear();
            txtPasillo.Clear();
            txtEstanteria.Clear();
            txtNivel.Clear();
            txtCelda.Clear();
            txtDescripcion.Clear();
            cbAlmacen.SelectedIndex = -1;
            cbArticulo.SelectedIndex = -1;
        }

        private void dataGridUbicaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridUbicaciones.Rows[e.RowIndex];

                txtUbicacionID.Text = row.Cells["UbicacionID"].Value?.ToString() ?? "";
                cbAlmacen.SelectedValue = row.Cells["AlmacenID"].Value ?? 0;
                cbArticulo.SelectedValue = row.Cells["ArticuloID"].Value ?? 0;
                txtZona.Text = row.Cells["Zona"].Value?.ToString() ?? "";
                txtPasillo.Text = row.Cells["Pasillo"].Value?.ToString() ?? "";
                txtEstanteria.Text = row.Cells["Estanteria"].Value?.ToString() ?? "";
                txtNivel.Text = row.Cells["Nivel"].Value?.ToString() ?? "";
                txtCelda.Text = row.Cells["Celda"].Value?.ToString() ?? "";
                txtDescripcion.Text = row.Cells["Descripcion"].Value?.ToString() ?? "";
            }
        }
    }
}
