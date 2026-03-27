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
    public partial class FrmSeleccionAnimal : Form
    {

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        public int AnimalID { get; private set; }
        public string AnimalNombre { get; private set; }

        public FrmSeleccionAnimal()
        {
            InitializeComponent();
            CargarComboEspecie();
            CargarAnimales();
        }

        private void CargarComboEspecie()
        {
            // Asumiendo que tienes una tabla Especies con campo Nombre
            var especies = db.Especie
                             .Select(e => e.NombreEspecie)
                             .Distinct()
                             .ToList();

            cbEspecie.Items.Clear();
            cbEspecie.Items.Add("Todas");
            cbEspecie.Items.AddRange(especies.ToArray());

        }

        private void CargarAnimales()
        {
            string idTexto = txtBuscarID.Text.Trim();
            string especieSeleccionada = cbEspecie.Text;

            var animales = db.Animal.AsQueryable();

            // Filtrar por ID si se escribió uno
            if (!string.IsNullOrEmpty(idTexto) && int.TryParse(idTexto, out int id))
            {
                animales = animales.Where(a => a.AnimalID == id);
            }

            // Filtrar por especie (excepto si es "Todas")
            if (!string.IsNullOrEmpty(especieSeleccionada) && especieSeleccionada != "Todas")
            {
                animales = animales.Where(a => a.Especie.NombreEspecie == especieSeleccionada);
            }

            // Seleccionar solo los campos necesarios, después de filtrar
            var listaAnimales = animales
                .Select(a => new
                {
                    a.AnimalID,
                    NombreAnimal = a.NombreAnimal ?? "Sin nombre",
                    Especie = a.Especie.NombreEspecie,
                    Raza = a.Raza.NombreRaza
                })
                .ToList();

            dgvAnimales.DataSource = listaAnimales;

            // Asignar nombres a las columnas (opcional pero útil)
            if (dgvAnimales.Columns.Count > 0)
            {
                dgvAnimales.Columns[0].Name = "AnimalID";
                dgvAnimales.Columns[1].Name = "NombreAnimal";
                dgvAnimales.Columns[2].Name = "Especie";
                dgvAnimales.Columns[3].Name = "Raza";
            }
        }
        private void FrmSeleccionAnimal_Load(object sender, EventArgs e)
        {

        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            if (dgvAnimales.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un animal de la lista.");
                return;
            }

            var fila = dgvAnimales.SelectedRows[0];

            // Validación segura
            if (fila.Cells["AnimalID"].Value == null)
            {
                MessageBox.Show("El animal seleccionado no tiene un ID válido.");
                return;
            }

            AnimalID = Convert.ToInt32(fila.Cells["AnimalID"].Value);

            // Asegurarse que la columna 'NombreAnimal' existe y tiene datos
            if (dgvAnimales.Columns.Contains("NombreAnimal"))
            {
                var nombreValor = fila.Cells["NombreAnimal"].Value;
                AnimalNombre = nombreValor != null ? nombreValor.ToString() : "Sin nombre";
            }
            else
            {
                AnimalNombre = "Sin nombre";
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarAnimales();
        }
    }
}
