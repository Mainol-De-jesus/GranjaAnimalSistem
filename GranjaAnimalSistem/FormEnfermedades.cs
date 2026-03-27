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
    public partial class FormEnfermedades : Form
    {
        public FormEnfermedades()
        {
            InitializeComponent();
        }

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        private void FormEnfermedades_Load(object sender, EventArgs e)
        {
            CargarEspecies();
            CargarEnfermedades();
        }


        private void CargarEspecies()
        {
            cbEspecie.DataSource = db.Especie.ToList();
            cbEspecie.DisplayMember = "NombreEspecie"; // Usa el campo real que muestra el nombre
            cbEspecie.ValueMember = "EspecieID";
        }

        private void CargarEnfermedades()
        {
            dgvEnfermedades.DataSource = db.Enfermedades
                .Select(e => new {
                    e.EnfermedadID,
                    e.NombreEnfermedad,
                    e.Descripcion,
                    e.Sintomas,
                    Especie = e.Especie.NombreEspecie
                }).ToList();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            Enfermedades nueva = new Enfermedades()
            {
                NombreEnfermedad = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                Sintomas = txtSintomas.Text,
                EspecieID = (int)cbEspecie.SelectedValue
            };

            db.Enfermedades.Add(nueva);
            db.SaveChanges();
            CargarEnfermedades();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtSintomas.Clear();
            cbEspecie.SelectedIndex = 0;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvEnfermedades.CurrentRow != null)
            {
                int id = (int)dgvEnfermedades.CurrentRow.Cells["EnfermedadID"].Value;
                var enfermedad = db.Enfermedades.Find(id);
                if (enfermedad != null)
                {
                    enfermedad.NombreEnfermedad = txtNombre.Text;
                    enfermedad.Descripcion = txtDescripcion.Text;
                    enfermedad.Sintomas = txtSintomas.Text;
                    enfermedad.EspecieID = (int)cbEspecie.SelectedValue;

                    db.SaveChanges();
                    CargarEnfermedades();
                    LimpiarCampos();
                }
            }
        }

        private void dgvEnfermedades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEnfermedades.CurrentRow != null)
            {
                txtNombre.Text = dgvEnfermedades.CurrentRow.Cells["NombreEnfermedad"].Value.ToString();
                txtDescripcion.Text = dgvEnfermedades.CurrentRow.Cells["Descripcion"].Value.ToString();
                txtSintomas.Text = dgvEnfermedades.CurrentRow.Cells["Sintomas"].Value.ToString();
                cbEspecie.Text = dgvEnfermedades.CurrentRow.Cells["Especie"].Value.ToString();
            }
        }
    }
}
