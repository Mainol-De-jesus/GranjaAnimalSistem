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
    public partial class FormTiposDiagnosticos : Form
    {
        public FormTiposDiagnosticos()
        {
            InitializeComponent();
            CargarTiposDiagnostico();
        }
       
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        private void CargarTiposDiagnostico()
        {
            dgvTiposDiagnostico.DataSource = db.TipoDiagnostico
                .Select(td => new {
                    td.TipoDiagnosticoID,
                    td.Nombre,
                    td.Descripcion
                }).ToList();
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            TipoDiagnostico nuevo = new TipoDiagnostico()
            {
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text
            };

            db.TipoDiagnostico.Add(nuevo);
            db.SaveChanges();
            CargarTiposDiagnostico();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
        }

        private void dgvTiposDiagnostico_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvTiposDiagnostico.CurrentRow != null)
            {
                txtNombre.Text = dgvTiposDiagnostico.CurrentRow.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = dgvTiposDiagnostico.CurrentRow.Cells["Descripcion"].Value.ToString();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvTiposDiagnostico.CurrentRow != null)
            {
                int id = (int)dgvTiposDiagnostico.CurrentRow.Cells["TipoDiagnosticoID"].Value;
                var tipo = db.TipoDiagnostico.Find(id);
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

        private void FormTiposDiagnosticos_Load(object sender, EventArgs e)
        {

        }
    }
}
