using DALL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FormSalidasAlmacen : Form
    {
        int UsuarioActualID {  get; set; }
        GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        private List<DetalleSalida> articulosEnSalida = new List<DetalleSalida>();
        private bool articulosCargados = false;
        public FormSalidasAlmacen(int usuarioActualID)
        {
            InitializeComponent();
            CargarArticulos();
            CargarTiposArticulo();
            ConfigurarDataGridViewSalida();
            UsuarioActualID = usuarioActualID;

            comboBoxArticulo.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTipoArticulo.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxLote.DropDownStyle = ComboBoxStyle.DropDownList;

        }


        private void CargarArticulos()
        {
            articulosCargados = false;
            var articulos = db.Articulo
                              .Select(a => new
                              {
                                  a.ArticuloID,
                                  a.Nombre,
                                  a.Presentacion
                              })
                              .ToList();

            comboBoxArticulo.DataSource = articulos;
            comboBoxArticulo.DisplayMember = "Nombre";
            comboBoxArticulo.ValueMember = "ArticuloID";
            comboBoxArticulo.SelectedIndex = -1;
            articulosCargados = true;
        }

        private void CargarTiposArticulo()
        {
            var tipos = db.TipoArticulo
                          .Select(t => new
                          {
                              t.TipoArticuloID,
                              t.NombreArticulo
                          })
                          .ToList();

            comboBoxTipoArticulo.DataSource = tipos;
            comboBoxTipoArticulo.DisplayMember = "NombreArticulo";
            comboBoxTipoArticulo.ValueMember = "TipoArticuloID";
            comboBoxTipoArticulo.SelectedIndex = -1;
        }

        private void CargarArticulosPorTipo(int tipoArticuloID)
        {
            var articulos = db.Articulo
                              .Where(a => a.TipoArticuloID == tipoArticuloID)
                              .Select(a => new
                              {
                                  a.ArticuloID,
                                  a.Nombre,
                                  a.Presentacion
                              })
                              .ToList();

            comboBoxArticulo.DataSource = articulos;
            comboBoxArticulo.DisplayMember = "Nombre";
            comboBoxArticulo.ValueMember = "ArticuloID";
        }

        private void CargarLotesPorArticulo(int articuloID)
        {
            var lotes = db.InventarioActual
                .Where(i => i.ArticuloID == articuloID && i.CantidadDisponible > 0)
                .Select(i => new
                {
                    i.InventarioID,
                    Lote = i.Lote ?? "Sin lote",
                    i.FechaVencimiento,
                    i.CantidadDisponible
                })
                .ToList();

            comboBoxLote.DataSource = lotes;
            comboBoxLote.DisplayMember = "Lote";
            comboBoxLote.ValueMember = "InventarioID";
        }


        private void ActualizarGridArticulos()
        {
            dataGridViewArticulos.DataSource = null;
            dataGridViewArticulos.DataSource = articulosEnSalida
                .Select(a => new
                {
                    a.ArticuloID,
                    Nombre = db.Articulo.Find(a.ArticuloID).Nombre,
                    a.Presentacion,
                    a.Cantidad
                }).ToList();
            ConfigurarDataGridViewSalida();
        }

        private bool ValidarCampos()
        {
            if (comboBoxTipoArticulo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un tipo de artículo.");
                return false;
            }

            if (comboBoxArticulo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un artículo.");
                return false;
            }

            if (comboBoxLote.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un lote disponible.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxPresentacion.Text))
            {
                MessageBox.Show("La presentación del artículo no puede estar vacía.");
                return false;
            }

            if (numericUpDownCantidad.Value <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a 0.");
                return false;
            }

            return true;
        }


        private void LimpiarCampos()
        {
            comboBoxArticulo.SelectedIndex = -1;
            comboBoxTipoArticulo.SelectedIndex = -1;
            textBoxPresentacion.Clear();
            numericUpDownCantidad.Value = 0;
            comboBoxLote.SelectedIndex = -1;
        }

        private void LimpiarDatos ()
        {
            textBoxNumOrden.Clear();
            textBoxObservaciones.Clear();
            dateTimePickerFechaSalida.Value = DateTime.Now;

        }



        private void btnAgregarLista_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            int inventarioID = (int)comboBoxLote.SelectedValue;
            int cantidadSolicitada = (int)numericUpDownCantidad.Value;

            var inventario = db.InventarioActual.Find(inventarioID);

            if (inventario == null)
            {
                MessageBox.Show("El lote seleccionado no es válido.");
                return;
            }

            if (cantidadSolicitada > inventario.CantidadDisponible)
            {
                MessageBox.Show("La cantidad solicitada excede la cantidad disponible en el lote.");
                return;
            }

            var detalle = new DetalleSalida
            {
                InventarioID = inventarioID,
                ArticuloID = (int)comboBoxArticulo.SelectedValue,
                Cantidad = cantidadSolicitada,
                Presentacion = textBoxPresentacion.Text
            };

            articulosEnSalida.Add(detalle);
            ActualizarGridArticulos();
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (articulosEnSalida.Count == 0)
            {
                MessageBox.Show("Agregue al menos un artículo antes de guardar.");
                return;
            }

            // Validación del número de orden (opcional, pero debe ser alfanumérico si se escribe)
            string numeroOrden = textBoxNumOrden.Text.Trim();

            if (!string.IsNullOrWhiteSpace(numeroOrden))
            {
                // Solo permitir letras, números, guiones
                Regex regexOrden = new Regex(@"^[A-Za-z0-9\-]+$");
                if (!regexOrden.IsMatch(numeroOrden))
                {
                    MessageBox.Show("El número de orden solo puede contener letras, números y guiones.", "Formato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Confirmación
            var confirm = MessageBox.Show("¿Desea guardar esta salida del almacén?",
                                          "Confirmación",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

            if (confirm == DialogResult.No) return;

            // Validación del número de orden opcional
            if (string.IsNullOrWhiteSpace(textBoxNumOrden.Text))
            {
                var respuesta = MessageBox.Show("¿Desea continuar sin asignar un número de orden? Se puede dejar vacío.",
                                                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (respuesta == DialogResult.No) return;
            }

            // Crear objeto salida
            var salida = new SalidaAlmacen
            {
                FechaSalida = dateTimePickerFechaSalida.Value,
                UsuarioID = UsuarioActualID,
                Observaciones = textBoxObservaciones.Text,
                NumOrden = textBoxNumOrden.Text
            };

            db.SalidaAlmacen.Add(salida);
            db.SaveChanges(); // Para obtener el ID de la salida generada

            // Insertar los detalles y descontar del inventario
            foreach (var detalle in articulosEnSalida)
            {
                detalle.SalidaID = salida.SalidaID;

                var inventario = db.InventarioActual.Find(detalle.InventarioID);
                if (inventario == null || inventario.CantidadDisponible < detalle.Cantidad)
                {
                    MessageBox.Show($"No hay suficiente inventario para el artículo ID {detalle.ArticuloID}. Operación cancelada.");
                    return;
                }

                inventario.CantidadDisponible -= detalle.Cantidad;
                inventario.FechaUltimaActualizacion = DateTime.Now;

                db.DetalleSalida.Add(detalle);
            }

            db.SaveChanges();

            MessageBox.Show("Salida registrada con éxito.");

            articulosEnSalida.Clear();
            ActualizarGridArticulos();
            LimpiarCampos();
            LimpiarDatos();
        }

        private void comboBoxTipoArticulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxTipoArticulo.SelectedValue != null && comboBoxTipoArticulo.SelectedValue is int tipoID)
            {
                // Cargar artículos del tipo seleccionado
                CargarArticulosPorTipo(tipoID);

                // Limpiar lotes y presentación ya que cambió el tipo
                comboBoxLote.DataSource = null;
                textBoxPresentacion.Clear();
            }
        }

        private void comboBoxArticulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxArticulo.SelectedIndex != -1 && comboBoxArticulo.SelectedValue != null)
            {
                if (int.TryParse(comboBoxArticulo.SelectedValue.ToString(), out int articuloID))
                {
                    // Mostrar presentación del artículo
                    var articulo = db.Articulo.Find(articuloID);
                    if (articulo != null)
                    {
                        textBoxPresentacion.Text = articulo.Presentacion;
                    }

                    // Cargar los lotes disponibles del artículo
                    CargarLotesPorArticulo(articuloID);
                }
            }
        }


        private void ConfigurarDataGridViewSalida()
        {
            dataGridViewArticulos.AutoGenerateColumns = false;
            dataGridViewArticulos.Columns.Clear();

            // Columna: Artículo
            var colArticulo = new DataGridViewTextBoxColumn
            {
                HeaderText = "Artículo",
                DataPropertyName = "ArticuloID",
                Width = 150,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
            };
            dataGridViewArticulos.Columns.Add(colArticulo);

            // Columna: Presentación
            var colPresentacion = new DataGridViewTextBoxColumn
            {
                HeaderText = "Presentación",
                DataPropertyName = "Presentacion",
                Width = 150,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
            };
            dataGridViewArticulos.Columns.Add(colPresentacion);

            // Columna: Cantidad
            var colCantidad = new DataGridViewTextBoxColumn
            {
                HeaderText = "Cantidad",
                DataPropertyName = "Cantidad",
                Width = 80,
                DefaultCellStyle = {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            Format = "N0"
        }
            };
            dataGridViewArticulos.Columns.Add(colCantidad);

            // Columna: Inventario ID (o Lote)
            var colLote = new DataGridViewTextBoxColumn
            {
                HeaderText = "Lote",
                DataPropertyName = "InventarioID",
                Width = 100,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            };
            dataGridViewArticulos.Columns.Add(colLote);

            // Estilos generales
            dataGridViewArticulos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridViewArticulos.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGridViewArticulos.RowHeadersVisible = false;
            dataGridViewArticulos.AllowUserToAddRows = false;
            dataGridViewArticulos.AllowUserToResizeRows = false;
            dataGridViewArticulos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewArticulos.MultiSelect = false;
            dataGridViewArticulos.BackgroundColor = Color.White;
            dataGridViewArticulos.GridColor = Color.LightGray;
        }

    }
}
