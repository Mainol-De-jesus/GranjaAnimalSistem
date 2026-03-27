using BLL;
using BLL.DTOS;
using DALL.Models;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FormUsuarios : Form
    {
        private FormularioPrincipal mainForm;

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private FormGestionPersonal formGestionPersonal;

        public FormUsuarios(FormularioPrincipal mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            dataGridViewUsuarios.CellClick += dataGridViewUsuarios_CellClick;
        }

        public FormUsuarios(FormGestionPersonal formGestionPersonal)
        {
            InitializeComponent();
            this.formGestionPersonal = formGestionPersonal;
            dataGridViewUsuarios.CellClick += dataGridViewUsuarios_CellClick;
        }

        public void CargarDatos()
        {
            try
            {
                dataGridViewUsuarios.DataSource = UsuariosBLL.GetAllUsuarios();
            }
            catch (Exception e)
            {
                MessageBox.Show("Ha ocurrido un error" + e.Message);
            }
        }

        private void FormUsuarios_Load(object sender, EventArgs e)
        {
            CargarDatos();
            AgregarColumnasIconos();
            EstilizarDataGridView();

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
            dataGridViewUsuarios.Columns.Add(editarColumna);

            // Columna de desbloquear
            DataGridViewImageColumn desbloquearColumna = new DataGridViewImageColumn();
            desbloquearColumna.Name = "Desbloquear";
            desbloquearColumna.HeaderText = "Desbloquear";
            desbloquearColumna.Image = Properties.Resources.Unlock; // Asegúrate de tener este ícono en Resources
            desbloquearColumna.Width = 40;
            desbloquearColumna.ImageLayout = DataGridViewImageCellLayout.Zoom;
            desbloquearColumna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewUsuarios.Columns.Add(desbloquearColumna);
        }


        private void EstilizarDataGridView()
        {
            var dgv = dataGridViewUsuarios;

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


        private void dataGridViewUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string nombreColumna = dataGridViewUsuarios.Columns[e.ColumnIndex].Name;

                // ✅ Obtiene el objeto DTO directamente desde la fila
                UsuarioDTO usuario = dataGridViewUsuarios.Rows[e.RowIndex].DataBoundItem as UsuarioDTO;

                if (usuario == null)
                    return;

                if (nombreColumna == "Editar")
                {
                    int id = usuario.ID;
                    string nombre = usuario.Nombre ?? "";
                    string cedula = usuario.Cedula ?? "";
                    string correo = usuario.CorreoElec ?? "";
                    string direccion = usuario.Direccion ?? "";
                    string contraseña = usuario.Contraseña ?? "";
                    string estatus = usuario.Estatus ?? "Activo";
                    int rolID = ObtenerRolIDPorNombre(usuario.Rol);
                    DateTime fechaRegistro = usuario.Fecha_registro ?? DateTime.MinValue;

                    // Mostrar el formulario con los datos
                    FormAgregarActualizarUsuario formEditar = new FormAgregarActualizarUsuario(id, nombre, cedula, correo, direccion, contraseña, estatus, rolID, fechaRegistro);
                    formEditar.TopLevel = false;
                    formEditar.Dock = DockStyle.Fill;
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
                }
                else if (nombreColumna == "Desbloquear")
                {
                    if (usuario.Bloqueado)

                    {
                        DialogResult result = MessageBox.Show($"¿Desea desbloquear al usuario {usuario.Nombre}?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            DesbloquearUsuario(usuario.ID);
                        }
                    }
                    else
                    {
                        MessageBox.Show("El usuario no está bloqueado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void DesbloquearUsuario(int usuarioID)
        {
            try
            {
                var usuario = db.Usuarios.FirstOrDefault(u => u.UsuarioID == usuarioID);

                if (usuario != null)
                {
                    usuario.Bloqueado = false;
                    usuario.IntentosFallidos = 0;
                    db.SaveChanges();

                    MessageBox.Show("Usuario desbloqueado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos(); // Refrescar DataGridView
                }
                else
                {
                    MessageBox.Show("No se encontró el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al desbloquear el usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public int ObtenerRolIDPorNombre(string nombreRol)
        {
            
            
                var rol = db.Rol.FirstOrDefault(r => r.Nombre == nombreRol);
                return rol != null ? rol.RolID : 0;
            
        }


        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Valores por defecto para un nuevo usuario
            int idUsuario = 0; // indica nuevo usuario
            string nombre = "";
            string cedula = "";
            string correo = "";
            string direccion = "";
            string contraseña = "";
            string estatus = "Activo"; // o el valor que uses por defecto
            int rolID = -1; // rol por defecto, ajusta según tu lógica
            DateTime fechaRegistro = DateTime.Now;

            // Crear el formulario con valores por defecto
            FormAgregarActualizarUsuario agregarUsuario = new FormAgregarActualizarUsuario(idUsuario, nombre, cedula, correo, direccion, contraseña, estatus, rolID, fechaRegistro);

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
    }
}
