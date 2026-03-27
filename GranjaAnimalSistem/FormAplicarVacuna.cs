using BLL;
using DALL.Models;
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
    public partial class FormAplicarVacuna : Form
    {
        private FormularioPrincipal mainForm;
        public int UsuarioActualID { get; set; }

        private int _detalleVacunaID;

        public string AnimalID
        {
            get { return txtAnimalID.Text; }
            set { txtAnimalID.Text = value; }
        }
        public FormAplicarVacuna(int usuarioActualID, int detalleVacunaID, FormAnimales formAnimales)
        {
            InitializeComponent();
            _detalleVacunaID = detalleVacunaID;
            txtDetalleID.Text = _detalleVacunaID.ToString();
            UsuarioActualID = usuarioActualID;
        }
        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private void FormAplicarVacuna_Load(object sender, EventArgs e)
        {
            CargarDatos();
            CargarCondiciones();
        }

        public void CargarDatos()
        {

            var detalle = db.DetalleVacuna.Include("Articulo").FirstOrDefault(d => d.DetalleVacunaID == _detalleVacunaID);
            if (detalle != null)
            {
                txtDetalleID.Text = detalle.DetalleVacunaID.ToString();

                // Mostrar el artículo seleccionado (puedes usar un TextBox o Label en vez del Combo)
                txtArticulo.Text = detalle.Articulo.Nombre;
                txtArticulo.Tag = detalle.ArticuloID;  // Guardas el ID en el Tag
            }

            var vacunas = (from v in db.Vacuna
                           select new
                           {
                               v.VacunaID,
                               v.NombreVacuna
                           }).ToList();

            cmbVacuna.DataSource = vacunas;
            cmbVacuna.DisplayMember = "NombreVacuna";
            cmbVacuna.ValueMember = "VacunaID";
            cmbVacuna.SelectedIndex = -1;

        }

        private void CargarCondiciones()
        {
            var condiciones = db.CondicionAnimal
                                .Select(c => new { c.CondicionID, c.TipoCondicion })
                                .ToList();

            cmbCondiciones.DataSource = condiciones;
            cmbCondiciones.DisplayMember = "TipoCondicion";
            cmbCondiciones.ValueMember = "CondicionID";
        }


        private void btnGuardarAplicacion_Click(object sender, EventArgs e)
        {
            // Confirmación del usuario
            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro que desea guardar la aplicación de la vacuna?",
                "Confirmar Aplicación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion != DialogResult.Yes)
                return;

            // Validar AnimalID
            if (string.IsNullOrWhiteSpace(txtAnimalID.Text))
            {
                MessageBox.Show("Debe especificar un ID de Animal.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAnimalID.Focus();
                return;
            }

            if (!int.TryParse(txtAnimalID.Text, out int animalID))
            {
                MessageBox.Show("El ID de Animal debe ser un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAnimalID.Focus();
                return;
            }

            // Validar selección de Vacuna
            if (cmbVacuna.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar una vacuna.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbVacuna.Focus();
                return;
            }

            // Validar selección de Condición
            if (cmbCondiciones.SelectedIndex < 0)
            {
                MessageBox.Show("Debe asignar un estado de salud.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbCondiciones.Focus();
                return;
            }

            // Validar selección de DetalleVacuna
            if (cmbDetalleVacuna.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar la presentación/dosis de la vacuna (Detalle).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbDetalleVacuna.Focus();
                return;
            }

            // Validar Artículo asociado
            if (txtArticulo.Tag == null)
            {
                MessageBox.Show("El detalle de la vacuna seleccionada no tiene un artículo asociado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar fecha próxima aplicación
            if (dtpProximaAplicacion.Checked && dtpProximaAplicacion.Value <= dtpFechaAplicacion.Value)
            {
                MessageBox.Show("La fecha de próxima aplicación debe ser posterior a la fecha de aplicación actual.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dtpProximaAplicacion.Focus();
                return;
            }

            // Validar longitud de Observaciones (opcional)
            if (txtObservaciones.Text.Length > 500)
            {
                MessageBox.Show("Las observaciones no pueden exceder los 500 caracteres.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtObservaciones.Focus();
                return;
            }

            // Si pasa todas las validaciones, procede a guardar la Aplicación de la Vacuna
            AplicarVacuna aplicacion = new AplicarVacuna
            {
                AnimalID = animalID,
                DetalleVacunaID = _detalleVacunaID,
                ArticuloID = Convert.ToInt32(txtArticulo.Tag),
                FechaAplicacion = dtpFechaAplicacion.Value,
                FechaProximaAplicacion = dtpProximaAplicacion.Checked ? dtpProximaAplicacion.Value : (DateTime?)null,
                Observaciones = txtObservaciones.Text.Trim(),
                UsuarioID = UsuarioActualID,
                FechaRegistro = DateTime.Now
            };

            bool guardado = AplicarVacunaBLL.GuardarAplicacion(aplicacion);

            if (guardado)
            {
                try
                {
                    // NUEVO PASO: Registrar en EstadoSaludAnimal
                    EstadoSaludAnimal nuevoEstado = new EstadoSaludAnimal
                    {
                        AnimalID = animalID,
                        VacunaID = Convert.ToInt32(cmbVacuna.SelectedValue),
                        CondicionID = Convert.ToInt32(cmbCondiciones.SelectedValue),  // <-- Tomar Condicion desde Combo
                        FechaEstado = DateTime.Now,
                        Observaciones = "Aplicación de vacuna: " + cmbVacuna.Text,
                        UsuarioID = UsuarioActualID
                    };

                    db.EstadoSaludAnimal.Add(nuevoEstado);
                    db.SaveChanges();

                    MessageBox.Show("Vacuna aplicada correctamente y Estado de Salud registrado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ocurrió un error al registrar el Estado de Salud: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Ocurrió un error al aplicar la vacuna", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbVacuna_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbVacuna.SelectedIndex >= 0 && cmbVacuna.SelectedValue != null)
            {
                int vacunaID;
                bool esNumero = int.TryParse(cmbVacuna.SelectedValue.ToString(), out vacunaID);

                if (esNumero)
                {
                    var detalles = db.DetalleVacuna
                                    .Include("Articulo")
                                    .Where(d => d.VacunaID == vacunaID)
                                    .Select(d => new
                                    {
                                        d.DetalleVacunaID,
                                        Descripcion = d.Articulo.Nombre + " - " + d.Dosis + " - Intervalo: " + d.FrecuenciaIntervalo + " días"
                                    })
                                    .ToList();

                    cmbDetalleVacuna.DataSource = detalles;
                    cmbDetalleVacuna.DisplayMember = "Descripcion";
                    cmbDetalleVacuna.ValueMember = "DetalleVacunaID";
                    cmbDetalleVacuna.SelectedIndex = -1;

                    // Limpiar selección previa
                    txtDetalleID.Text = "";
                    txtArticulo.Text = "";
                    txtArticulo.Tag = null;
                }
            }
        }

        private void cmbDetalleVacuna_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDetalleVacuna.SelectedIndex >= 0 && cmbDetalleVacuna.SelectedValue != null)
            {
                int detalleVacunaID;
                bool esNumero = int.TryParse(cmbDetalleVacuna.SelectedValue.ToString(), out detalleVacunaID);

                if (esNumero)
                {
                    var detalle = db.DetalleVacuna.Include("Articulo").FirstOrDefault(d => d.DetalleVacunaID == detalleVacunaID);

                    if (detalle != null)
                    {
                        _detalleVacunaID = detalle.DetalleVacunaID;
                        txtDetalleID.Text = _detalleVacunaID.ToString();

                        if (detalle.Articulo != null)
                        {
                            txtArticulo.Text = detalle.Articulo.Nombre;
                            txtArticulo.Tag = detalle.ArticuloID;
                        }
                        else
                        {
                            txtArticulo.Text = "No asociado";
                            txtArticulo.Tag = null;
                        }
                    }
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Preguntar si realmente desea cancelar
            DialogResult confirmacion = MessageBox.Show(
                "¿Está seguro que desea cancelar la aplicación de la vacuna?",
                "Cancelar Operación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.Yes)
            {
                this.Close();  // Cierra el formulario
            }
        }
    }
}
