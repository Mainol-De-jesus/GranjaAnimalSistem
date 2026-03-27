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
    public partial class FormProcedenciasAnimales : Form
    {
        public FormProcedenciasAnimales()
        {
            InitializeComponent();
        }

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormProcedenciasAnimales_Load(object sender, EventArgs e)
        {
            CargarProcedencias();
        }


        private void CargarProcedencias()
        {
            dgvProcedencia.DataSource = db.Procedencia
                .Select(e => new {
                    e.ProcedenciaID,
                    e.NombreProcedencia,
                    e.Descripcion,
                }).ToList();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Procedencia nueva = new Procedencia()
            {
                NombreProcedencia = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
            };

            db.Procedencia.Add(nueva);
            db.SaveChanges();
            CargarProcedencias();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvProcedencia.CurrentRow != null)
            {
                int id = (int)dgvProcedencia.CurrentRow.Cells["ProcedenciaID"].Value;
                var procedencia = db.Procedencia.Find(id);
                if (procedencia != null)
                {
                    procedencia.NombreProcedencia = txtNombre.Text;
                    procedencia.Descripcion = txtDescripcion.Text;
                    db.SaveChanges();
                    CargarProcedencias();
                    LimpiarCampos();
                }
            }
        }

        private void dgvProcedencia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProcedencia.CurrentRow != null)
            {
                txtNombre.Text = dgvProcedencia.CurrentRow.Cells["NombreProcedencia"].Value.ToString();
                txtDescripcion.Text = dgvProcedencia.CurrentRow.Cells["Descripcion"].Value.ToString();
            }
        }
    }
}
