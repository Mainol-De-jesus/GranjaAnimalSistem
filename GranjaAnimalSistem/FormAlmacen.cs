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
    public partial class FormAlmacen : Form
    {
        public FormAlmacen()
        {
            InitializeComponent();
        }
         GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormAlmacen_Load(object sender, EventArgs e)
        {
            CargarComboTipoArticulo();
            CargarGridAlmacenes();
        }

        private void CargarComboTipoArticulo()
        {
           
                comboBoxTipoArticulo.DataSource = db.TipoArticulo.ToList();
                comboBoxTipoArticulo.DisplayMember = "NombreArticulo";
                comboBoxTipoArticulo.ValueMember = "TipoArticuloID";
                comboBoxTipoArticulo.SelectedIndex = -1;
            
        }

        private void CargarGridAlmacenes()
        {
           
                dataGridViewAlmacen.DataSource = db.Almacen
                    .Select(a => new {
                        a.AlmacenID,
                        a.Nombre,
                        a.TipoArticuloID,
                        a.Descripcion
                    }).ToList();

            // Autoajustar columnas al contenido
            dataGridViewAlmacen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // Autoajustar filas al contenido
            dataGridViewAlmacen.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Opcional: evitar que el usuario agregue filas manualmente
            dataGridViewAlmacen.AllowUserToAddRows = false;


        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var almacen = new Almacen
            {
                Nombre = textBoxNombre.Text,
                TipoArticuloID = comboBoxTipoArticulo.SelectedValue != null ?
                            (int?)comboBoxTipoArticulo.SelectedValue : null,
                Descripcion = textBoxDescripcion.Text
            };

            db.Almacen.Add(almacen);
            db.SaveChanges();
            MessageBox.Show("Almacén agregado exitosamente.");
            CargarGridAlmacenes();
            LimpiarControles();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBoxID.Text, out int id))
            {
              
                    var almacen = db.Almacen.Find(id);
                    if (almacen != null)
                    {
                        almacen.Nombre = textBoxNombre.Text;
                        almacen.TipoArticuloID = comboBoxTipoArticulo.SelectedValue != null ?
                                                  (int?)comboBoxTipoArticulo.SelectedValue : null;
                        almacen.Descripcion = textBoxDescripcion.Text;

                        db.SaveChanges();
                        MessageBox.Show("Almacén actualizado correctamente.");
                        CargarGridAlmacenes();
                        LimpiarControles();
                    }
                
            }
        }

        private void dataGridViewAlmacen_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewAlmacen.Rows[e.RowIndex];
                textBoxID.Text = row.Cells["AlmacenID"].Value.ToString();
                textBoxNombre.Text = row.Cells["Nombre"].Value.ToString();
                comboBoxTipoArticulo.SelectedValue = row.Cells["TipoArticuloID"].Value;
                textBoxDescripcion.Text = row.Cells["Descripcion"].Value?.ToString();
            }
        }

        private void LimpiarControles()
        {
            textBoxID.Clear();
            textBoxNombre.Clear();
            comboBoxTipoArticulo.SelectedIndex = -1;
            textBoxDescripcion.Clear();
        }
    }
}
