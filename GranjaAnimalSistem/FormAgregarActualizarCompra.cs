using BLL;
using DALL.Extensiones;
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
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Text.RegularExpressions;


namespace GranjaAnimalSistem
{
    public partial class FormAgregarActualizarCompra: Form
    {
        public int UsuarioActualID { get; set; }

        List<DetalleComprasArticulos> listaDetalles = new List<DetalleComprasArticulos>();

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();
        public FormAgregarActualizarCompra(int UsuarioID)
        {
            InitializeComponent();
            UsuarioActualID = UsuarioID;
            CargarDatos();

            // Asignar eventos KeyPress
            txtDescripcion.KeyPress += SoloTexto_KeyPress;

            txtCantidad.KeyPress += SoloNumeros_KeyPress;
            txtPrecioUnitario.KeyPress += SoloNumeros_KeyPress;
            txtDescuentoDetalle.KeyPress += SoloNumeros_KeyPress;
            txtImpuestoDetalle.KeyPress += SoloNumeros_KeyPress;

        }

        CompraArticulos articulo = new CompraArticulos();

        public void CargarDatos ()
        {
       
            comboBoxArticulo.DisplayMember = "NOMBRE";
            comboBoxArticulo.ValueMember = "ARTICULO_ID";
            comboBoxArticulo.DataSource = ArticulosBLL.GetAllArticulos();
            comboBoxArticulo.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxArticulo.SelectedIndex = -1;

            comboBoxProveedor.DisplayMember = "Nombre";
            comboBoxProveedor.ValueMember =   "ProveedorID";
            comboBoxProveedor.DataSource = ProveedoresBLL.GetAllProveedor();
            comboBoxProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProveedor.SelectedIndex = -1;
            labelUnidadMedida.Text = "";


            comboBoxTipoPago.Items.Clear();

            comboBoxTipoPago.Items.Add("-- Seleccione --");
            comboBoxTipoPago.Items.Add("Efectivo");
            comboBoxTipoPago.Items.Add("Transferencia");
            comboBoxTipoPago.Items.Add("Cheque");
            comboBoxTipoPago.Items.Add("Tarjeta");
            comboBoxTipoPago.Items.Add("Crédito");

            comboBoxTipoPago.SelectedIndex = 0;
            comboBoxTipoPago.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        //DateTimePicker dtpFechaCompra = new DateTimePicker();

        private string ObtenerNombrePresentacionPorArticulo(int articuloID)
        {
            var articulo = db.Articulo.FirstOrDefault(a => a.ArticuloID == articuloID);

            // Si el nombre de la presentación está directamente en la propiedad "Presentacion" de Articulo (como un string)
            return articulo?.Presentacion ?? "Unidad no encontrada";
        }


        private void FormAgregarActualizarCompra_Load(object sender, EventArgs e)
        {
            CargarDatos();
            ConfigurarGrid();
        }


        private void comboBoxArticulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxArticulo.SelectedValue != null && int.TryParse(comboBoxArticulo.SelectedValue.ToString(), out int articuloID))
            {
                labelUnidadMedida.Text = ObtenerNombrePresentacionPorArticulo(articuloID);
            }
        }

        // Permitir solo números decimales
        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Solo permitir un punto decimal
            System.Windows.Forms.TextBox txt = sender as System.Windows.Forms.TextBox;
            if (e.KeyChar == '.' && txt.Text.Contains('.'))
            {
                e.Handled = true;
            }
        }

        // Permitir solo texto (letras y espacios)
        private void SoloTexto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }



        private void RefrescarGrid()
        {
            var tabla = listaDetalles.Select(d => new
            {
                d.ArticuloID,
                d.Descripcion,
                d.Cantidad,
                d.PrecioUnitario,
                Subtotal = d.Cantidad * d.PrecioUnitario,
                d.Descuento,
                d.Impuesto,
                TotalLinea = d.TotalLinea
            }).ToList();

            dgvDetalles.DataSource = null;
            dgvDetalles.DataSource = tabla;

            // Calcular y mostrar totales
            decimal subtotal = listaDetalles.Sum(d => d.Cantidad * d.PrecioUnitario) ?? 0m;
            labelSubTotal.Text = subtotal.ToString("C2");

            decimal totalDescuento = listaDetalles.Sum(d => d.Descuento) ?? 0m;
            decimal totalImpuesto = listaDetalles.Sum(d => d.Impuesto) ?? 0m;
            decimal totalFinal = subtotal - totalDescuento + totalImpuesto;

            labelTotalCompra.Text = totalFinal.ToString("C2");
        }

        private void LimpiarDetalle()
        {
            txtDescripcion.Clear();
            txtCantidad.Clear();
            txtPrecioUnitario.Clear();
            txtDescuentoDetalle.Clear();
            txtImpuestoDetalle.Clear();
            txtNota.Clear();
            comboBoxArticulo.SelectedIndex = -1;
        }

        private void LimpiarFormulario()
        {
            textBoxNumeroFactura.Clear();
            textBoxCompFiscal.Clear();
            dateTimePickerFechaCompra.Value = DateTime.Today;
            comboBoxTipoPago.SelectedIndex = 0;
            comboBoxProveedor.SelectedIndex = -1;
            comboBoxArticulo.SelectedIndex = -1;
            listaDetalles.Clear();
            RefrescarGrid();
            LimpiarDetalle();
        }

        private void ConfigurarGrid()
        {
            dgvDetalles.Columns.Clear();
            dgvDetalles.AutoGenerateColumns = false;
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Artículo ID (oculto)
            var colArticuloID = new DataGridViewTextBoxColumn
            {
                HeaderText = "ID Artículo",
                DataPropertyName = "ArticuloID",
                Visible = false
            };
            dgvDetalles.Columns.Add(colArticuloID);

            // Descripción
            var colDescripcion = new DataGridViewTextBoxColumn
            {
                HeaderText = "Descripción",
                DataPropertyName = "Descripcion",
                Width = 200
            };
            dgvDetalles.Columns.Add(colDescripcion);

            // Cantidad
            var colCantidad = new DataGridViewTextBoxColumn
            {
                HeaderText = "Cantidad",
                DataPropertyName = "Cantidad",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            };
            dgvDetalles.Columns.Add(colCantidad);

            // Precio Unitario
            var colPrecio = new DataGridViewTextBoxColumn
            {
                HeaderText = "Precio Unitario",
                DataPropertyName = "PrecioUnitario",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            };
            dgvDetalles.Columns.Add(colPrecio);

            // Subtotal (calculado)
            var colSubtotal = new DataGridViewTextBoxColumn
            {
                HeaderText = "Subtotal",
                DataPropertyName = "Subtotal",  // <-- Este campo debe existir en el Select() de RefrescarGrid
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            };
            dgvDetalles.Columns.Add(colSubtotal);

            // Descuento
            var colDescuento = new DataGridViewTextBoxColumn
            {
                HeaderText = "Descuento",
                DataPropertyName = "Descuento",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            };
            dgvDetalles.Columns.Add(colDescuento);

            // Impuesto
            var colImpuesto = new DataGridViewTextBoxColumn
            {
                HeaderText = "Impuesto",
                DataPropertyName = "Impuesto",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            };
            dgvDetalles.Columns.Add(colImpuesto);

            // Total Línea
            var colTotalLinea = new DataGridViewTextBoxColumn
            {
                HeaderText = "Total Línea",
                DataPropertyName = "TotalLinea",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight }
            };
            dgvDetalles.Columns.Add(colTotalLinea);
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (comboBoxArticulo.SelectedItem == null || comboBoxArticulo.SelectedIndex == 0)
            {
                MessageBox.Show("Debe seleccionar un artículo.");
                comboBoxArticulo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Debe ingresar una descripción para el artículo.");
                txtDescripcion.Focus();
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Debe ingresar una cantidad válida (mayor a 0).");
                txtCantidad.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrecioUnitario.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Debe ingresar un precio unitario válido (mayor a 0).");
                txtPrecioUnitario.Focus();
                return;
            }

            if (!decimal.TryParse(txtDescuentoDetalle.Text, out decimal descuento))
                descuento = 0;

            if (!decimal.TryParse(txtImpuestoDetalle.Text, out decimal impuesto))
                impuesto = 0;

            var detalle = new DetalleComprasArticulos
            {
                ArticuloID = Convert.ToInt32(comboBoxArticulo.SelectedValue),
                Descripcion = txtDescripcion.Text.Trim(),
                Cantidad = cantidad,
                PrecioUnitario = precio,
                Descuento = descuento,
                Impuesto = impuesto
            };

            listaDetalles.Add(detalle);
            RefrescarGrid();
            LimpiarDetalle();
        }

        private void btnGuardarCompra_Click(object sender, EventArgs e)
        {
            if (comboBoxProveedor.SelectedItem == null || comboBoxProveedor.SelectedIndex == 0)
            {
                MessageBox.Show("Debe seleccionar un proveedor.");
                comboBoxProveedor.Focus();
                return;
            }

            string numeroFactura = textBoxNumeroFactura.Text.Trim();

            // Validar que no esté vacío
            if (string.IsNullOrWhiteSpace(numeroFactura))
            {
                MessageBox.Show("El número de factura no puede estar vacío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que solo contenga letras, números y guiones
            Regex regexFactura = new Regex(@"^[A-Za-z0-9\-]+$");
            if (!regexFactura.IsMatch(numeroFactura))
            {
                MessageBox.Show("El número de factura solo puede contener letras, números y guiones.", "Formato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listaDetalles.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un detalle a la compra.");
                return;
            }

            if (comboBoxTipoPago.SelectedItem == null || comboBoxTipoPago.SelectedIndex == 0)
            {
                MessageBox.Show("Por favor, de agregar el metodo de pago.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("¿Deseas registrar esta compra?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
            
            decimal subtotal = listaDetalles.Sum(d => d.Cantidad * d.PrecioUnitario) ?? 0m;
            decimal totalDescuento = listaDetalles.Sum(d => d.Descuento) ?? 0m;
            decimal totalImpuesto = listaDetalles.Sum(d => d.Impuesto) ?? 0m;

            decimal totalFinal = subtotal - totalDescuento + totalImpuesto;

            labelSubTotal.Text = subtotal.ToString("C2");
            labelTotalCompra.Text = totalFinal.ToString("C2");

            if (totalFinal < 0)
            {
                MessageBox.Show("El total de la compra no puede ser negativo.");
                return;
            }

            var compra = new CompraArticulos
            {
                ProveedorID = Convert.ToInt32(comboBoxProveedor.SelectedValue),
                FechaCompra = dateTimePickerFechaCompra.Value,
                FechaRegistroCompra = DateTime.Now,
                IDFactura = textBoxNumeroFactura.Text.Trim(),
                CompFiscal = textBoxCompFiscal.Text.Trim(),  // Opcional
                SubTotal = subtotal,
                Descuento = totalDescuento,
                Impuesto = totalImpuesto,
                TotalCompra = totalFinal,
                TipoPago = comboBoxTipoPago.SelectedItem != null ? comboBoxTipoPago.SelectedItem.ToString() : "No especificado",
                Nota = txtNota.Text.Trim(),  // Opcional
                UsuarioID = UsuarioActualID
            };

            bool resultado = ComprasUtensiliosBLL.GuardarCompra(compra, listaDetalles);

            if (resultado)
            {
                MessageBox.Show("Compra registrada correctamente. Ahora debe registrar la entrada de los artículos.");
                int idCompra = ComprasUtensiliosBLL.UltimoIDCompraRegistrada();

                FormEntradasArticulos formEntrada = new FormEntradasArticulos(UsuarioActualID, idCompra, listaDetalles);
                formEntrada.ShowDialog();

                LimpiarFormulario();
            }
            else
            {
                MessageBox.Show("Ocurrió un error al guardar la compra.");
            }

        }
    }

}
