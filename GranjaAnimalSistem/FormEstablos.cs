using BLL;
using DALL.Models;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FormEstablos: Form
    {
        public int UsuarioActualID { get; set; }
        private GMapOverlay markersOverlay;
        private GMarkerGoogle marker;
        private string rol { get; set; }
        public FormEstablos(FormularioPrincipal mainForm, int UsuarioID, string rol)
        {
            InitializeComponent();
            UsuarioActualID = UsuarioID;
            this.rol = rol;

            // Conexión de eventos
            //this.dataGridViewEstablos.CellClick += dataGridViewEstablos_CellClick;
            //this.dataGridViewEstablos.CellContentClick += dataGridViewEstablos_CellContentClick;
        }

        private void FormEstablos_Load(object sender, EventArgs e)
        {
            try
            {
                CargarDatos();
                AgregarBotonLupa();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el formulario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Bloquear controles si NO es administrador
            if (rol.ToLower() != "administrador")
            {
                // Ejemplo de controles que podrías bloquear
                btnAgregarNuevo.Enabled = false;
                btnEditar.Enabled = false;
                // etc.
            }
        }

        public void CargarDatos()
        {
            dataGridViewEstablos.DataSource = EstabloBLL.GetAllListaEstablos();
        }

        // Nuevo método para agregar el botón de lupa
        private void AgregarBotonLupa()
        {
            // Creamos la columna de botones
            DataGridViewImageColumn btnLupa = new DataGridViewImageColumn();
            btnLupa.Name = "Ver en Mapa";
            btnLupa.HeaderText = "Ver en Mapa";
            btnLupa.Image = new Bitmap(Properties.Resources.buscar, new Size(20, 20)); // Asegúrate de tener un recurso de imagen llamado 'lupa_icon'
            btnLupa.ImageLayout = DataGridViewImageCellLayout.Zoom;
            btnLupa.Width = 80;
            btnLupa.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

            // Agregamos la columna al DataGridView
            dataGridViewEstablos.Columns.Add(btnLupa);
        }

        private void btnAgregarNuevo_Click(object sender, EventArgs e)
        {
            FormAgregarEstablos formRegistro = new FormAgregarEstablos(UsuarioActualID,true); // ← es nuevo
            formRegistro.ShowDialog();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dataGridViewEstablos.CurrentRow != null)
            {
                int establoID = Convert.ToInt32(dataGridViewEstablos.CurrentRow.Cells["ID"].Value);

                    FormAgregarEstablos formEditar = new FormAgregarEstablos(UsuarioActualID, establoID);
                    formEditar.ShowDialog();
        
            }
            else
            {
                MessageBox.Show("Seleccione un establo de la lista para editar.");
            }
        }

        private void dataGridViewEstablos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void dataGridViewEstablos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewEstablos.Columns[e.ColumnIndex].Name == "Ver en Mapa" && e.RowIndex >= 0)
            {
                var fila = dataGridViewEstablos.Rows[e.RowIndex];
                if (fila.Cells["Latitud"].Value != null && fila.Cells["Longitud"].Value != null)
                {
                    if (double.TryParse(fila.Cells["Latitud"].Value.ToString(), out double latitud) &&
                        double.TryParse(fila.Cells["Longitud"].Value.ToString(), out double longitud))
                    {
                        // Construye la URL de Google Maps
                        string url = $"https://www.google.com/maps/search/?api=1&query={latitud},{longitud}";

                        try
                        {
                            // Abre el navegador predeterminado con la URL
                            Process.Start(url);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"No se pudo abrir el navegador: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Las coordenadas de latitud o longitud no son válidas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Este establo no tiene coordenadas de GPS registradas.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
 
}
