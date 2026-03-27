using BLL;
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
    public partial class FormListadoVacunas : Form
    {
        private FormularioPrincipal mainForm;

        public  int UsuarioActualID {  get; set; }
        public FormListadoVacunas(int usuarioActualID)
        {
            InitializeComponent();
            UsuarioActualID = usuarioActualID;
        }

        private void FormListadoVacunas_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        public void CargarDatos()
        {
            dgvListadoVacunas.DataSource = VacunaBLL.ObtenerVacunasConDetalles();
        }

    }
}
