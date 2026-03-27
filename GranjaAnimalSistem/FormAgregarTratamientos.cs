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
    public partial class FormAgregarTratamientos : Form
    {

        private int usuarioID;
        private int animalID;
        private int diagnosticoID;
        private int CondicionID;


        public FormAgregarTratamientos(int usuarioID, int animalID, int diagnosticoID, int condicionID)
        {
            InitializeComponent();
            this.usuarioID = usuarioID;
            this.animalID = animalID;
            this.diagnosticoID = diagnosticoID;
            this.CondicionID = condicionID;

            // Puedes cargar estos valores directamente en los TextBox
            txtAnimalID.Text = animalID.ToString();
            txtDiagnosticoID.Text = diagnosticoID.ToString();
        }

        BindingList<DetalleTratamiento> listaDetalles = new BindingList<DetalleTratamiento>();

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        private void FormAgregarTratamientos_Load(object sender, EventArgs e)
        {
            ConfigurarGridEditable();
            CargarTipoTratamientos();
            CargarDetallesEnGrilla();
            CargarCondiciones();
            cmbCondiciones.SelectedValue = CondicionID;
        }

        private void CargarTipoTratamientos()
        {
            var tipos = db.TipoTratamiento
                          .Select(t => new { t.TipoTratamientoID, t.Nombre })
                          .ToList();

            tipos.Insert(0, new { TipoTratamientoID = 0, Nombre = "-- Seleccione --" });

            cbxTipoTratamiento.DataSource = tipos;
            cbxTipoTratamiento.DisplayMember = "Nombre";
            cbxTipoTratamiento.ValueMember = "TipoTratamientoID";
            cbxTipoTratamiento.SelectedIndex = 0;
        }

        private void CargarCondiciones()
        {
            var condiciones = db.CondicionAnimal
                                .Select(c => new { c.CondicionID, c.TipoCondicion })
                                .ToList();

            condiciones.Insert(0, new { CondicionID = 0, TipoCondicion = "-- Seleccione --" });

            cmbCondiciones.DataSource = condiciones;
            cmbCondiciones.DisplayMember = "TipoCondicion";
            cmbCondiciones.ValueMember = "CondicionID";
        }


        private void ConfigurarGridEditable()
        {

            dgvDetalles.AutoGenerateColumns = false;
            dgvDetalles.Columns.Clear();


            // Relacionar Detalle Diagnóstico (ComboBox)
            var detallesDiagnostico = db.DetalleDiagnosticoAnimal
                .Where(d => d.DiagnosticoID == diagnosticoID)
                .Select(d => new
                {
                    d.DetalleID,
                    Descripcion = d.Enfermedades.NombreEnfermedad + " - " + d.TipoDiagnostico.Nombre
                })
                .ToList();

            detallesDiagnostico.Insert(0, new { DetalleID = 0, Descripcion = "-- Seleccione Detalle --" });

            DataGridViewComboBoxColumn detalleDiagCol = new DataGridViewComboBoxColumn
            {
                HeaderText = "Detalle Diagnóstico",
                DataPropertyName = "DetalleID",
                DataSource = detallesDiagnostico,
                DisplayMember = "Descripcion",
                ValueMember = "DetalleID",
                FlatStyle = FlatStyle.Flat
            };
            dgvDetalles.Columns.Insert(0, detalleDiagCol);
          

            // Artículo (Medicamento)
            var articulos = db.Articulo
                .Where(a => a.TipoArticulo.NombreArticulo == "Medicamento")
                .Select(a => new { a.ArticuloID, a.Nombre })
                .ToList();

            articulos.Insert(0, new { ArticuloID = 0, Nombre = "-- Seleccione --" });

            DataGridViewComboBoxColumn articuloCol = new DataGridViewComboBoxColumn
            {
                HeaderText = "Medicamento",
                DataPropertyName = "ArticuloID",
                DataSource = articulos,
                DisplayMember = "Nombre",
                ValueMember = "ArticuloID",
                FlatStyle = FlatStyle.Flat
            };
            dgvDetalles.Columns.Add(articuloCol);

            // Dosis (TextBox, validaremos que sea numérico al guardar)
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Dosis",
                DataPropertyName = "Dosis"
            });

            // Medida (ComboBox)
            DataGridViewComboBoxColumn medidaCol = new DataGridViewComboBoxColumn
            {
                HeaderText = "Medida",
                DataPropertyName = "Medida",
                FlatStyle = FlatStyle.Flat
            };
            medidaCol.Items.AddRange("mg", "g", "ml", "L", "cc", "UI");
            dgvDetalles.Columns.Add(medidaCol);

            // Frecuencia Intervalo (TextBox, validaremos como número)
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Intervalo",
                DataPropertyName = "FrecuenciaIntervalo"
            });

            // Unidad Frecuencia (ComboBox)
            DataGridViewComboBoxColumn frecuenciaUniCol = new DataGridViewComboBoxColumn
            {
                HeaderText = "Unidad Frecuencia",
                DataPropertyName = "FrecuenciaUnidad",
                FlatStyle = FlatStyle.Flat
            };
            frecuenciaUniCol.Items.AddRange("Horas", "Días", "Semanas");
            dgvDetalles.Columns.Add(frecuenciaUniCol);
        }

        private void CargarDetallesEnGrilla()
        {
            dgvDetalles.DataSource = null;
            dgvDetalles.DataSource = listaDetalles;
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void GuardarTratamiento_Click(object sender, EventArgs e)
        {
            dgvDetalles.EndEdit();

            // Validación general del formulario
            if (cbxTipoTratamiento.SelectedIndex <= 0)
            {
                MessageBox.Show("Debe seleccionar un Tipo de Tratamiento.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpFechaInicio.Value.Date > dtpFechaFin.Value.Date)
            {
                MessageBox.Show("La Fecha de Inicio no puede ser mayor a la Fecha de Fin.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listaDetalles.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un detalle de tratamiento.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //// Validar cada detalle con la función detallada
            //ValidarDetallesEnGrilla();

            // Validación de los detalles
            foreach (var detalle in listaDetalles)
            {

                if (detalle.DetalleID == null || detalle.DetalleID == 0)
                {
                    MessageBox.Show("Existen detalles de tratamiento sin asociar a un Detalle del Diagnóstico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (detalle.ArticuloID == 0)
                {
                    MessageBox.Show("Existen detalles sin seleccionar un artículo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(detalle.Dosis) || !decimal.TryParse(detalle.Dosis, out decimal dosisValor) || dosisValor <= 0)
                {
                    MessageBox.Show("Existen detalles con Dosis inválida (debe ser un número mayor a cero).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(detalle.Medida))
                {
                    MessageBox.Show("Existen detalles sin especificar la Medida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (detalle.FrecuenciaIntervalo <= 0)
                {
                    MessageBox.Show("Existen detalles con un Intervalo inválido (debe ser un número mayor a cero).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(detalle.FrecuenciaUnidad))
                {
                    MessageBox.Show("Existen detalles sin especificar la Unidad de Frecuencia.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            }

            var confirmacion = MessageBox.Show("¿Está seguro de que desea registrar este tratamiento?", "Confirmar Registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacion != DialogResult.Yes)
                return;

            var nuevoTratamiento = new Tratamiento
            {
                TipoTratamientoID = Convert.ToInt32(cbxTipoTratamiento.SelectedValue),
                FechaInicio = dtpFechaInicio.Value.Date,
                FechaFin = dtpFechaFin.Value.Date,
                FechaRegistroTratamiento = DateTime.Now,
                Estado = "Activo",
                UsuarioID = usuarioID,
                DiagnosticoID = diagnosticoID
            };

            db.Tratamiento.Add(nuevoTratamiento);
            db.SaveChanges(); // Genera el TratamientoID

            foreach (var detalle in listaDetalles)
            {
                detalle.TratamientoID = nuevoTratamiento.TratamientoID;
                db.DetalleTratamiento.Add(detalle);
            }

            var nuevoEstado = new EstadoSaludAnimal
            {
                AnimalID = animalID,
                TratamientoID = nuevoTratamiento.TratamientoID,
                CondicionID = Convert.ToInt32(cmbCondiciones.SelectedValue),
                FechaEstado = DateTime.Now,
                Observaciones = "Inicio de tratamiento",
                UsuarioID = usuarioID
            };

            db.EstadoSaludAnimal.Add(nuevoEstado);
            db.SaveChanges();

            MessageBox.Show("Tratamiento registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarFormularioCompleto();

        }

        private void LimpiarFormularioCompleto()
        {
            cbxTipoTratamiento.SelectedIndex = 0;
            cmbCondiciones.SelectedIndex = 0;
            dtpFechaInicio.Value = DateTime.Today;
            dtpFechaFin.Value = DateTime.Today;
            listaDetalles.Clear();
            dgvDetalles.Refresh();
        }

        private void btnEliminarDetalle_Click(object sender, EventArgs e)
        {
            if (dgvDetalles.CurrentRow != null)
            {
                var detalle = dgvDetalles.CurrentRow.DataBoundItem as DetalleTratamiento;
                if (detalle != null)
                {
                    listaDetalles.Remove(detalle);
                    CargarDetallesEnGrilla();
                }
            }
        }

        private void dgvDetalles_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            string nombreColumna = dgvDetalles.Columns[e.ColumnIndex].HeaderText;
            int fila = e.RowIndex + 1; // (Fila comienza en 0, por eso +1)

            MessageBox.Show($"Error en la Fila {fila}, Columna '{nombreColumna}'. El valor ingresado no tiene el formato correcto.",
                            "Error de formato",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

            e.Cancel = true; // Cancela el error predeterminado.
        }
    }
}
