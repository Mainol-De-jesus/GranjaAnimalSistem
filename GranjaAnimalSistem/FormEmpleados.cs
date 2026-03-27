using BLL;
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
using static TheArtOfDevHtmlRenderer.Adapters.RGraphicsPath;

namespace GranjaAnimalSistem
{
    public partial class FormEmpleados : Form
    {
        private FormularioPrincipal mainForm;
        public int UsuarioActualID { get; set; }

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private FormGestionPersonal formGestionPersonal;

        public FormEmpleados(FormularioPrincipal mainForm, int  UsuarioID)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            UsuarioActualID = UsuarioID;
        }

        public FormEmpleados(FormGestionPersonal formGestionPersonal, int usuarioActualID)
        {
            InitializeComponent();
            this.formGestionPersonal = formGestionPersonal;
            UsuarioActualID = usuarioActualID;
        }

        private void AgregarColumnasIconos()
        {
            // Columna de editar
            DataGridViewImageColumn editarColumna = new DataGridViewImageColumn();
            editarColumna.Name = "Editar";
            editarColumna.HeaderText = "Editar"; // ✅ Mostrar texto
            editarColumna.Image = Properties.Resources.editar;
            editarColumna.Width = 40;
            editarColumna.ImageLayout = DataGridViewImageCellLayout.Zoom;
            editarColumna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewEmpleados.Columns.Add(editarColumna);
        }


        private void EstilizarDataGridView()
        {
            var dgv = dataGridViewEmpleados;

            // ✔ Estilo alternado (filas de diferente color)
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 255);

            // ✔ Eliminar el borde izquierdo (cabecera de fila)
            dgv.RowHeadersVisible = false;

            // ✔ Autoajuste de columnas al ancho del control
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ✔ Activar scroll horizontal y vertical
            dgv.ScrollBars = ScrollBars.Both;

            // ✔ Fuente moderna y limpia
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // ✔ Altura cómoda para cada fila
            dgv.RowTemplate.Height = 40;

            // Colores base
            dgv.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(245, 245, 255);
            dgv.ThemeStyle.BackColor = Color.White;
            dgv.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            dgv.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgv.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(33, 37, 41);
            dgv.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(100, 88, 255);
            dgv.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;

            // Cabecera
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(127, 191, 155);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 40;
            dgv.EnableHeadersVisualStyles = false;

            // Bordes y líneas
            // ✔ Bordes suaves
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.BorderStyle = BorderStyle.None;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // General
            dgv.RowTemplate.Height = 40;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Fuente
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // ✔ Selección completa de fila
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // ✔ Desactivar edición directa si es necesario
            dgv.ReadOnly = true;
        }


        public void CargarDatos()
        {
            dataGridViewEmpleados.DataSource = EmpleadosBLL.GetAllEmpleados();
            EstilizarDataGridView();
            AgregarColumnasIconos();
        }
        private void FormEmpleados_Load(object sender, EventArgs e)
        {
         CargarDatos();
        }

        private void btnAgregarNuevo_Click(object sender, EventArgs e)
        {
            // Valores por defecto para un nuevo usuario
            int? idEmpleado = null; // indica nuevo empleado
            string nombres = "";
            string apellidos = "";
            string cedula = "";
            string telefono = "";
            string direccion = "";
            DateTime fechaNac = DateTime.Now;
            string estatus = "";
            int? puestoID = null;
            string sexo = "";


            // Crear el formulario con valores por defecto
            FormAgregarActualizarEmpleado agregarUsuario = new FormAgregarActualizarEmpleado(
                 UsuarioActualID, idEmpleado, nombres, apellidos, cedula, telefono, direccion, estatus, puestoID, sexo, fechaNac);

            agregarUsuario.TopLevel = false;  // Permite incrustarlo en un panel
            agregarUsuario.Dock = DockStyle.Fill; // Ajusta el formulario al tamaño del panel
            agregarUsuario.FormBorderStyle = FormBorderStyle.None;

            // Obtener la instancia del formulario principal
            FormGestionPersonal mainForm = Application.OpenForms.OfType<FormGestionPersonal>().FirstOrDefault();

            if (mainForm != null)
            {
                // Limpiar el panel antes de agregar el nuevo formulario
                mainForm.panelPrincipal2.Controls.Clear();
                mainForm.panelPrincipal2.Controls.Add(agregarUsuario);
                agregarUsuario.Show();
            }
            else
            {
                MessageBox.Show("No se pudo encontrar el formulario principal.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public int ObtenerPuestoIDPorNombre(string nombreRol)
        {


            var rol = db.Puestos.FirstOrDefault(r => r.NombrePuesto == nombreRol);
            return rol != null ? rol.PuestoID : 0;

        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {

            if (dataGridViewEmpleados.CurrentRow != null)
            {
                int empleadoID = Convert.ToInt32(dataGridViewEmpleados.CurrentRow.Cells["Id"].Value);

                // Crear el formulario con UsuarioActualID y EmpleadoID
                FormAsignarEmpleadoEstablo agregarUsuario = new FormAsignarEmpleadoEstablo(UsuarioActualID, empleadoID);
                agregarUsuario.ShowDialog();
            }
            else
            {
                MessageBox.Show("Debes seleccionar un empleado primero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dataGridViewEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string nombreColumna = dataGridViewEmpleados.Columns[e.ColumnIndex].Name;

                if (nombreColumna == "Editar")
                {
                    int id = Convert.ToInt32(dataGridViewEmpleados.Rows[e.RowIndex].Cells["Id"].Value);
                    string nombre = dataGridViewEmpleados.Rows[e.RowIndex].Cells["Nombres"].Value.ToString();
                    string apellidos = dataGridViewEmpleados.Rows[e.RowIndex].Cells["Apellidos"].Value.ToString();
                    string cedula = dataGridViewEmpleados.Rows[e.RowIndex].Cells["Cedula"].Value.ToString();
                    string telefono = dataGridViewEmpleados.Rows[e.RowIndex].Cells["Telefono"].Value.ToString();
                    string direccion = dataGridViewEmpleados.Rows[e.RowIndex].Cells["Direccion"].Value.ToString();
                    int puestoID = ObtenerPuestoIDPorNombre(dataGridViewEmpleados.Rows[e.RowIndex].Cells["Puesto"].Value.ToString());
                    string sexo = dataGridViewEmpleados.Rows[e.RowIndex].Cells["Sexo"].Value.ToString();    // función extra
                    DateTime fechaRegistro = Convert.ToDateTime(dataGridViewEmpleados.Rows[e.RowIndex].Cells["Registro"].Value);
                    string fechaNac = dataGridViewEmpleados.Rows[e.RowIndex].Cells["FechaNacimiento"].Value.ToString();
                    string estatus = dataGridViewEmpleados.Rows[e.RowIndex].Cells["Estatus"].Value.ToString();
                  
                   

                    // Llamada al formulario con datos precargados
                    FormAgregarActualizarEmpleado formEditar = new FormAgregarActualizarEmpleado(UsuarioActualID, id, nombre, apellidos, cedula, telefono, direccion, estatus, puestoID,  sexo, Convert.ToDateTime(fechaNac));
                    formEditar.TopLevel = false;  // Permite incrustarlo en un panel
                    formEditar.Dock = DockStyle.Fill; // Ajusta el formulario al tamaño del panel
                    formEditar.FormBorderStyle = FormBorderStyle.None;

                    // Obtener la instancia del formulario principal
                    FormGestionPersonal mainForm = Application.OpenForms.OfType<FormGestionPersonal>().FirstOrDefault();

                    if (mainForm != null)
                    {
                        // Limpiar el panel antes de agregar el nuevo formulario
                        mainForm.panelPrincipal2.Controls.Clear();
                        mainForm.panelPrincipal2.Controls.Add(formEditar);
                        formEditar.Show();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo encontrar el formulario principal.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    //formEditar.ShowDialog();
                }
            }
        }
    }
}
