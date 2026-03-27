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
    public partial class FormTiposArticulos : Form
    {
        public FormTiposArticulos()
        {
            InitializeComponent();
            CargarTiposDiagnostico();
        }
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        private void CargarTiposDiagnostico()
        {
            dgvCatergoriaArticulos.DataSource = db.TipoArticulo
                .Select(td => new {
                    td.TipoArticuloID,
                    td.NombreArticulo,
                    td.Descripcion
                }).ToList();
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            TipoArticulo nuevo = new TipoArticulo()
            {
                NombreArticulo = txtNombre.Text,
                Descripcion = txtDescripcion.Text
            };

            db.TipoArticulo.Add(nuevo);
            db.SaveChanges();
            CargarTiposDiagnostico();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
        }

        private void dgvCatergoriaArticulos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtiene la fila completa en la que se hizo clic
                DataGridViewRow row = dgvCatergoriaArticulos.Rows[e.RowIndex];
                txtNombre.Text = Convert.ToString(row.Cells["NombreArticulo"].Value);
                txtDescripcion.Text = Convert.ToString(row.Cells["Descripcion"].Value);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvCatergoriaArticulos.CurrentRow != null)
            {
                int id = (int)dgvCatergoriaArticulos.CurrentRow.Cells["TipoArticuloID"].Value;
                var tipo = db.TipoArticulo.Find(id);
                if (tipo != null)
                {
                    tipo.NombreArticulo = txtNombre.Text;
                    tipo.Descripcion = txtDescripcion.Text;
                    db.SaveChanges();
                    CargarTiposDiagnostico();
                    LimpiarCampos();
                }
            }
        }
    }
}
