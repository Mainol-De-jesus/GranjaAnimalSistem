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
    public partial class FormTiposTratamientos : Form
    {
        public FormTiposTratamientos()
        {
            InitializeComponent();
            CargarTiposDiagnostico();
        }

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        private void CargarTiposDiagnostico()
        {
            dgvTiposTratamiento.DataSource = db.TipoTratamiento
                .Select(td => new {
                    td.TipoTratamientoID,
                    td.Nombre,
                    td.Descripcion
                }).ToList();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            TipoTratamiento nuevo = new TipoTratamiento()
            {
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text
            };

            db.TipoTratamiento.Add(nuevo);
            db.SaveChanges();
            CargarTiposDiagnostico();
            LimpiarCampos();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvTiposTratamiento.CurrentRow != null)
            {
                int id = (int)dgvTiposTratamiento.CurrentRow.Cells["TipoTratamientoID"].Value;
                var tipo = db.TipoTratamiento.Find(id);
                if (tipo != null)
                {
                    tipo.Nombre = txtNombre.Text;
                    tipo.Descripcion = txtDescripcion.Text;
                    db.SaveChanges();
                    CargarTiposDiagnostico();
                    LimpiarCampos();
                }
            }
        }

        private void dgvTiposTratamiento_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvTiposTratamiento.CurrentRow != null)
            {
                txtNombre.Text = dgvTiposTratamiento.CurrentRow.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = dgvTiposTratamiento.CurrentRow.Cells["Descripcion"].Value.ToString();
            }
        }
    }
}
