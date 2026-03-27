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
    public partial class FormCrearUbicacionFisica : Form
    {
        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        private int articuloID;
        public FormCrearUbicacionFisica(int articuloID)
        {
            InitializeComponent();
            this.articuloID = articuloID;
        }

        private void FormCrearUbicacionFisica_Load(object sender, EventArgs e)
        {
            CargarDatos();
            // Preseleccionar y bloquear el Artículo
            cbArticulo.SelectedValue = articuloID;
            cbArticulo.Enabled = false;
        }



        private void CargarDatos()
        {
            cbAlmacen.DataSource = db.Almacen.ToList();
            cbAlmacen.DisplayMember = "Nombre";
            cbAlmacen.ValueMember = "AlmacenID";

            var articulo = db.Articulo.Where(a => a.ArticuloID == articuloID)
                           .Select(a => new { a.ArticuloID, a.Nombre })
                           .ToList();

            cbArticulo.DataSource = articulo;
            cbArticulo.DisplayMember = "Nombre";
            cbArticulo.ValueMember = "ArticuloID";

        }

        private bool ubicacionGuardada = false;

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (cbAlmacen.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un almacén.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbArticulo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un artículo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtZona.Text) ||
                string.IsNullOrWhiteSpace(txtPasillo.Text) ||
                string.IsNullOrWhiteSpace(txtEstanteria.Text) ||
                string.IsNullOrWhiteSpace(txtNivel.Text) ||
                string.IsNullOrWhiteSpace(txtCelda.Text))
            {
                MessageBox.Show("Complete todos los campos obligatorios (Zona, Pasillo, Estantería, Nivel, Celda).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirmación
            DialogResult confirmacion = MessageBox.Show("¿Desea guardar esta ubicación física?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacion != DialogResult.Yes) return;

            // Agregado
            UbicacionFisica ubicacion = new UbicacionFisica()
            {
                AlmacenID = Convert.ToInt32(cbAlmacen.SelectedValue),
                ArticuloID = Convert.ToInt32(cbArticulo.SelectedValue),
                Zona = txtZona.Text,
                Pasillo = txtPasillo.Text,
                Estanteria = txtEstanteria.Text,
                Nivel = txtNivel.Text,
                Celda = txtCelda.Text,
                Descripcion = txtDescripcion.Text
            };

            db.UbicacionFisica.Add(ubicacion);
            db.SaveChanges();

            MessageBox.Show("Ubicación guardada correctamente.");
            LimpiarCampos();
            ubicacionGuardada = true;  // ← Indicamos que sí guardó
            this.Close();  // ← Cerrar el formulario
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

        private void FormCrearUbicacionFisica_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ubicacionGuardada)
            {
                MessageBox.Show("Debe agregar la ubicación física antes de continuar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }
    }
}
