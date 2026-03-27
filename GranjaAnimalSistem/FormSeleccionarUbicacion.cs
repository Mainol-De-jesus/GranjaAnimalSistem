using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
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
    public partial class FormSeleccionarUbicacion : Form
    {
        public decimal SelectedLatitude { get; private set; }
        public decimal SelectedLongitude { get; private set; }

        private GMapOverlay markersOverlay;
        private GMarkerGoogle marker;

        public FormSeleccionarUbicacion()
        {
            InitializeComponent();
            this.Load += FormSeleccionarUbicacion_Load;
            this.gMapControl1.MouseClick += gMapControl1_MouseClick;
            this.btnAceptar.Click += btnAceptar_Click;
        }

        private void FormSeleccionarUbicacion_Load(object sender, EventArgs e)
        {
            // Configurar el mapa
            gMapControl1.DragButton = MouseButtons.Left;
            gMapControl1.CanDragMap = true;
            gMapControl1.MapProvider = OpenStreetMapProvider.Instance;
            GMap.NET.GMaps.Instance.Mode = AccessMode.ServerAndCache;

            // Posición inicial (Santo Domingo)
            gMapControl1.Position = new PointLatLng(18.4861, -69.9312);
            gMapControl1.MinZoom = 2;
            gMapControl1.MaxZoom = 20;
            gMapControl1.Zoom = 12;

            markersOverlay = new GMapOverlay("markers");
            gMapControl1.Overlays.Add(markersOverlay);

            // Estilos
            gMapControl1.BorderStyle = BorderStyle.FixedSingle;
            gMapControl1.BackColor = System.Drawing.Color.LightGray;

            // Configurar el layout del formulario
            this.Text = "Seleccionar Ubicación del Establo";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new System.Drawing.Size(800, 600);

            // Agregar controles si no están en el diseñador
            // Label de instrucciones
            Label labelInstruccion = new Label();
            labelInstruccion.Text = "Haz clic en el mapa para seleccionar la ubicación.";
            labelInstruccion.Location = new System.Drawing.Point(10, 10);
            labelInstruccion.AutoSize = true;
            this.Controls.Add(labelInstruccion);

        }

        private void gMapControl1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                PointLatLng puntoSeleccionado = gMapControl1.FromLocalToLatLng(e.X, e.Y);

                // Limpiar marcador anterior
                markersOverlay.Markers.Clear();

                // Crear y añadir nuevo marcador
                marker = new GMarkerGoogle(puntoSeleccionado, GMarkerGoogleType.red_dot);
                markersOverlay.Markers.Add(marker);

                // Actualizar las propiedades públicas
                SelectedLatitude = (decimal)puntoSeleccionado.Lat;
                SelectedLongitude = (decimal)puntoSeleccionado.Lng;
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (SelectedLatitude != 0 && SelectedLongitude != 0)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Por favor, haz clic en el mapa para seleccionar una ubicación.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
