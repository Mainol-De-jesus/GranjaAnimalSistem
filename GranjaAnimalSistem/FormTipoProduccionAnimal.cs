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
    public partial class FormTipoProduccionAnimal : Form
    {
        public FormTipoProduccionAnimal()
        {
            InitializeComponent();
        }
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormTipoProduccionAnimal_Load(object sender, EventArgs e)
        {
            CargarTipos();
        }


        private void CargarTipos()
        {
            dgvTipoProduccion.DataSource = db.TipoProduccion
                .Select(e => new {
                    e.TipoProduccionID,
                    e.Nombre,
                    e.Descripcion,
                }).ToList();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            TipoProduccion nueva = new TipoProduccion()
            {
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
            };

            db.TipoProduccion.Add(nueva);
            db.SaveChanges();
            CargarTipos();
            LimpiarCampos();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvTipoProduccion.CurrentRow != null)
            {
                int id = (int)dgvTipoProduccion.CurrentRow.Cells["TipoProduccionID"].Value;
                var produccion = db.TipoProduccion.Find(id);
                if (produccion != null)
                {
                    produccion.Nombre = txtNombre.Text;
                    produccion.Descripcion = txtDescripcion.Text;
                    db.SaveChanges();
                    CargarTipos();
                    LimpiarCampos();
                }
            }
        }

        private void dgvTipoProduccion_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvTipoProduccion.CurrentRow != null)
            {
                txtNombre.Text = dgvTipoProduccion.CurrentRow.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = dgvTipoProduccion.CurrentRow.Cells["Descripcion"].Value.ToString();
            }
        }
    }
}
