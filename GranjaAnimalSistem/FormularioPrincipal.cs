using BLL;
using DALL;
using DALL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Media;


namespace GranjaAnimalSistem
{
    public partial class FormularioPrincipal: Form
    {

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public int UsuarioActualID { get; set; }

        private string rol { get; set; }

        public FormularioPrincipal(int usuarioID, string rol)
        {
            InitializeComponent();
            this.UsuarioActualID = usuarioID;
            this.rol = rol;
            MostrarNombreUsuario();
            ConfigurarBarraNavegacion();

        }




        public void MostrarNombreUsuario()
        {
            string nombreUsuario = UsuarioDAL.ObtenerNombreUsuario(UsuarioActualID);
            label2.Text = nombreUsuario;


            byte[] foto = UsuarioDAL.ObtenerFotoPerfil(UsuarioActualID);
            if (foto != null && foto.Length > 0)
            {
                using (var ms = new MemoryStream(foto))
                {
                    picUsuario.Image = Image.FromStream(ms);
                }
            }

        }


        public void ActualizarFotoPerfil()
        {
            if (SesionActual.FotoPerfil != null && SesionActual.FotoPerfil.Length > 0)
            {
                using (var ms = new MemoryStream(SesionActual.FotoPerfil))
                {
                    picUsuario.Image = new Bitmap(Image.FromStream(ms));
                }
            }
        }

        public void ActualizarNombreUsuario()
        {
            if (SesionActual.UsuarioActual != null)
            {
                label2.Text = SesionActual.UsuarioActual.NombreUsuario;
            }
        }



        private void ConfigurarBarraNavegacion()
        {
            label2.ForeColor = System.Drawing.Color.White;
            label2.Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold);

        }

        private void AbrirFormularioEnPanel(Form formulario)
        {
            panelDashboard.SendToBack();  // Oculta el dashboard poniéndolo detrás

            if (panelPrincipal2.Controls.OfType<Form>().Any())
            {
                var currentForm = panelPrincipal2.Controls.OfType<Form>().First();
                currentForm.Close();
            }

            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.TopLevel = false;
            formulario.Dock = DockStyle.Fill;
            panelPrincipal2.Controls.Add(formulario);
            panelPrincipal2.Tag = formulario;
            formulario.BringToFront(); // Asegúrate de que el formulario quede arriba
            formulario.Show();
        }


        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btbMaximizar_Click(object sender, EventArgs e)
        {

            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
               
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
              
            }
          

        }

        private void btnMinimixar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        public Panel PanelCentral
        {
            get { return panelPrincipal2; }
        }

        private Panel panelDashboard;

        private void FormularioPrincipal_Load(object sender, EventArgs e)
        {
            // Mostrar el rol en el ComboBox y bloquearlo
            comboBoxRolUsuario.Items.Clear();
            comboBoxRolUsuario.Items.Add(rol);
            comboBoxRolUsuario.SelectedIndex = 0;
            comboBoxRolUsuario.Enabled = false; // No editable

            // Bloquear controles si NO es administrador
            if (rol.ToLower() != "administrador")
            {
                // Ejemplo de controles que podrías bloquear
                btnPersonal.Enabled = false;
                btnReportes.Enabled = false;
                btnConfiguraciones.Enabled = false;
                // etc.
            }

            panelDashboard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.White,
                Visible = true
            };

            panelPrincipal2.Controls.Add(panelDashboard);
            CargarVistaInicio();
        }


        private void CargarVistaInicio()
        {
            panelDashboard.Controls.Clear(); // Limpia SOLO el dashboard panel

            string nombreUsuario = UsuarioDAL.ObtenerNombreUsuario(UsuarioActualID); // ← Tu método que retorna el nombre.

            var lblSaludo = new Label
            {
                Text = $"Hola, {nombreUsuario} 👋",
                AutoSize = true,
                Font = new Font("Arial", 18, FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new Point(20, 10)
            };

            var lblBienvenida = new Label
            {
                Text = "Bienvenido al sistema de gestión",
                AutoSize = true,
                Font = new Font("Arial", 14, FontStyle.Regular),
                ForeColor = System.Drawing.Color.FromArgb(44, 62, 80),
                Location = new Point(20, 50)
            };

            var espacio = new Panel
            {
                Size = new Size(panelDashboard.Width, 30),
                Location = new Point(0, 80),
                BackColor = System.Drawing.Color.Transparent
            };

            FlowLayoutPanel dashboardPanel = GenerarDashboardCards();


            // Añadir controles en orden
            panelDashboard.Controls.Add(lblSaludo);
            panelDashboard.Controls.Add(lblBienvenida);
            panelDashboard.Controls.Add(espacio);
            panelDashboard.Controls.Add(dashboardPanel);

            panelDashboard.AutoScroll = true;

            panelDashboard.BringToFront();
            panelDashboard.Visible = true;
        }

        private FlowLayoutPanel GenerarDashboardCards()
        {
            FlowLayoutPanel flowPanel = new FlowLayoutPanel
            {
                Size = new Size(1300, 937),
                WrapContents = true,
                Padding = new Padding(10),
                Margin = new Padding(10),
                AutoScroll = true,
                Location = new Point(20, 120)
            };

                    var cards = new List<ucDashboardCard>
            {
                new ucDashboardCard
                {
                    Descripcion = "Total Animales",
                    Valor = ValoresEstadisticos.ObtenerTotalAnimales().ToString(),
                    ColorFondo = ColorTranslator.FromHtml("#2ecc71"),
                    Icono = Properties.Resources.cow,
                    Size = new Size(200, 160),
                    Margin = new Padding(8)
                },
                new ucDashboardCard
                {
                    Descripcion = "Animales Tratados",
                    Valor = ValoresEstadisticos.ObtenerAnimalesTratados().ToString(),
                    ColorFondo = ColorTranslator.FromHtml("#3498db"),
                    Icono = Properties.Resources.medicine,
                    Size = new Size(200, 160),
                    Margin = new Padding(8)
                },
                new ucDashboardCard
                {
                    Descripcion = "En Tratamiento",
                    Valor = ValoresEstadisticos.ObtenerEnTratamiento().ToString(),
                    ColorFondo = ColorTranslator.FromHtml("#e67e22"),
                    Icono = Properties.Resources.treatment,
                    Size = new Size(200, 160),
                    Margin = new Padding(8)
                },
                new ucDashboardCard
                {
                    Descripcion = "Vacunados",
                    Valor = ValoresEstadisticos.ObtenerVacunados().ToString(),
                    ColorFondo = ColorTranslator.FromHtml("#9b59b6"),
                    Icono = Properties.Resources.vaccine,
                    Size = new Size(200, 160),
                    Margin = new Padding(8)
                },
                //new ucDashboardCard
                //{
                //    Descripcion = "Sin Vacuna",
                //    Valor = ValoresEstadisticos.ObtenerSinVacuna().ToString(),
                //    ColorFondo = ColorTranslator.FromHtml("#e74c3c"),
                //    Icono = Properties.Resources.alert,
                //    Size = new Size(200, 160),
                //    Margin = new Padding(8)
                //},
                new ucDashboardCard
                {
                    Descripcion = "Enfermos",
                    Valor = ValoresEstadisticos.ObtenerEnfermos().ToString(),
                    ColorFondo = ColorTranslator.FromHtml("#f39c12"),
                    Icono = Properties.Resources.sick,
                    Size = new Size(200, 160),
                    Margin = new Padding(8)
                }
    };

            cards.ForEach(card => flowPanel.Controls.Add(card));
            return flowPanel;
        }

        private void proveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormProveedores nuevoFormulario = new FormProveedores();
            AbrirFormularioEnPanel(nuevoFormulario);
        }
        
        private void toolStripMenuItemTratamiento_Click(object sender, EventArgs e)
        {
            FormTratamiento nuevoFormulario = new FormTratamiento(UsuarioActualID);
            AbrirFormularioEnPanel(nuevoFormulario);
        }


        private void articulosGeneralesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormArticulosGenerales nuevoFormulario = new FormArticulosGenerales(this);
            AbrirFormularioEnPanel(nuevoFormulario);
        }


        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {

        }


        private void proveedorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormProveedores nuevoFormulario = new FormProveedores();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void compraDeArticulosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAgregarActualizarCompra nuevoFormulario = new FormAgregarActualizarCompra(UsuarioActualID);
            AbrirFormularioEnPanel(nuevoFormulario);
        }




        private void enfermedadesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormEnfermedades nuevoFormulario = new FormEnfermedades();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void animalesTratadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAnimalesTratados nuevoFormulario = new FormAnimalesTratados();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void tiposDeArticulosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTiposArticulos nuevoFormulario = new FormTiposArticulos();
            AbrirFormularioEnPanel(nuevoFormulario);
        }



        private void btnPersonal_Click(object sender, EventArgs e)
        {
            FormGestionPersonal nuevoFormulario = new FormGestionPersonal(UsuarioActualID);
            AbrirFormularioEnPanel(nuevoFormulario);
        }


        private void toolStripMenuItemEstablo_Click(object sender, EventArgs e)
        {
            FormEstablos nuevoFormulario = new FormEstablos(this, UsuarioActualID, rol);
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void toolStripMenuItemTipoProduccion_Click(object sender, EventArgs e)
        {
            FormTipoProduccionAnimal nuevoFormulario = new FormTipoProduccionAnimal();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void btnCerrarSesion_Click_2(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Seguro que desea cerrar sesión?", "Confirmar cierre de sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // 1. Ocultar o cerrar el FormularioPrincipal
                this.Hide();

                // 2. Crear una instancia del formulario de inicio de sesión (FormLogin)
                FormLogin login = new FormLogin();

                // 3. Mostrar el formulario de inicio de sesión
                login.ShowDialog();

                // Al cerrar el menú, cerramos la aplicación completamente
                this.Close(); ;


            }
        }

        private void toolStripMenuItemAnimales_Click(object sender, EventArgs e)
        {
            FormAnimales nuevoFormulario = new FormAnimales(this, UsuarioActualID, rol);
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void toolStripMenuItemRaza_Click(object sender, EventArgs e)
        {
            FormRazas nuevoFormulario = new FormRazas();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void toolStripMenuItemEspecie_Click(object sender, EventArgs e)
        {
            FormEspecies nuevoFormulario = new FormEspecies();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void toolStripMenuItemProcedencias_Click(object sender, EventArgs e)
        {
            FormProcedenciasAnimales nuevoFormulario = new FormProcedenciasAnimales();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void toolStripMenuItemProduccion_Click(object sender, EventArgs e)
        {
            FormProduccionAnimal nuevoFormulario = new FormProduccionAnimal(UsuarioActualID);
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItemVacunas_Click(object sender, EventArgs e)
        {
            FormVacuna nuevoFormulario = new FormVacuna(UsuarioActualID);
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void listadoDeVacunasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormListadoVacunas nuevoFormulario = new FormListadoVacunas(UsuarioActualID);
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            FormReportes nuevoFormulario = new FormReportes();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void listadoDeAlmacenesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAlmacen nuevoFormulario = new FormAlmacen();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void ubicacionesFisicasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormUbicacionFisica nuevoFormulario = new FormUbicacionFisica();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void inventarioActualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormInventarioActual nuevoFormulario = new FormInventarioActual();
            AbrirFormularioEnPanel(nuevoFormulario);
        }


        private void registrarSalidasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSalidasAlmacen nuevoFormulario = new FormSalidasAlmacen(UsuarioActualID);
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void toolStripMenuItem19_Click(object sender, EventArgs e)
        {
            FormAsignacionesEmpleados nuevoFormulario = new FormAsignacionesEmpleados(UsuarioActualID);
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void toolStripMenuItem20_Click(object sender, EventArgs e)
        {
            FormAsignacionesAnimales nuevoFormulario = new FormAsignacionesAnimales(UsuarioActualID);
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            // Cierra el formulario abierto si hay alguno
            if (panelPrincipal2.Controls.OfType<Form>().Any())
            {
                var currentForm = panelPrincipal2.Controls.OfType<Form>().First();
                currentForm.Close();
            }

            CargarVistaInicio(); // Muestra el dashboard
        }

        private void btnConfiguraciones_Click(object sender, EventArgs e)
        {
            FrmConfiguracionEmpresa configEmpresa = new FrmConfiguracionEmpresa();
            configEmpresa.ShowDialog();
        }

        private void configUsuario_Click(object sender, EventArgs e)
        {
            var usuario = db.Usuarios.FirstOrDefault(u => u.UsuarioID == UsuarioActualID);

            FrmConfiguracion nuevoFormulario = new FrmConfiguracion(usuario, this);

            // Suscribirse al evento
            nuevoFormulario.UsuarioActualizado += () =>
            {
                SesionActual.UsuarioActual = usuario;  // o recarga si quieres
                label2.Text = usuario.NombreUsuario;  // actualizar etiqueta con nuevo nombre             
                ActualizarFotoPerfil();  // Actualizar foto y nombre
                ActualizarNombreUsuario();
                SesionActual.ActualizarFotoPerfil();
                MostrarNombreUsuario(); // Esto recarga el nombre y la imagen del PictureBox
            };

            nuevoFormulario.ShowDialog();
        }

        private void listadoDeAnimalesEnfermosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormListaAnimalesEnfermos nuevoFormulario = new FormListaAnimalesEnfermos(UsuarioActualID);
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void tiposDeDiagnosticosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTiposDiagnosticos nuevoFormulario = new FormTiposDiagnosticos();
            AbrirFormularioEnPanel(nuevoFormulario);
        }

        private void tiposDeTratamientosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormTiposTratamientos nuevoFormulario = new FormTiposTratamientos();
            AbrirFormularioEnPanel(nuevoFormulario);
        }
    }
}
