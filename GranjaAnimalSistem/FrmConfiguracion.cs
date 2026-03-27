using BLL;
using DALL;
using DALL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FrmConfiguracion : Form
    {
        private Usuarios usuarioActual;
        private Image nuevoLogo = null;
        private FormularioPrincipal formularioPrincipal;
        public FrmConfiguracion(Usuarios usuario, FormularioPrincipal principal)
        {
            InitializeComponent();
            usuarioActual = usuario;
            CargarDatos();
            this.formularioPrincipal = principal;
        }

        private void FrmConfiguracion_Load(object sender, EventArgs e)
        {
            EstablecerModoEdicion(false);
            esAdministrador = usuarioActual.Rol?.Nombre?.ToLower() == "administrador"; 
            btnEditar.Text = "Editar";
        }



        public static string EncriptarContraseña(string contraseña)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(contraseña);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder resultado = new StringBuilder();
                foreach (byte b in hash)
                    resultado.Append(b.ToString("x2"));

                return resultado.ToString();
            }
        }

        private bool ValidarContraseñaFuerte(string contraseña)
        {
            string patron = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$";
            return Regex.IsMatch(contraseña, patron);
        }

        private bool esAdministrador = false; 

        private void EstablecerModoEdicion(bool habilitar)
        {
            // Controles a bloquear/desbloquear
            txtNombre.Enabled = false;
            txtCorreo.Enabled = habilitar;
            txtContraseñaActual.Enabled = habilitar;
            txtNuevaContraseña.Enabled = habilitar;
            txtDireccion.Enabled = habilitar;
            txtConfirmarContraseña.Enabled = habilitar; // Nuevo campo
            btnCambiarPerfilUsuario.Enabled = habilitar;
            btnGuardar.Enabled = habilitar;
        }

        private void CargarDatos()
        {
            var usuarioID = usuarioActual.UsuarioID;
            usuarioActual = UsuarioDAL.ObtenerUsuarioPorID(usuarioID);

            txtNombre.Text = usuarioActual.NombreUsuario;
            txtCorreo.Text = usuarioActual.CorreoElectronico;
            txtDireccion.Text = usuarioActual.Direccion;
            txtContraseñaActual.Text = "";
            txtNuevaContraseña.Text = "";


            if (usuarioActual.FotoPerfil != null)
            {
                using (var ms = new MemoryStream(usuarioActual.FotoPerfil))
                {
                    picFotoPerfil.Image = Image.FromStream(ms);
                }
            }

        }

        public event Action UsuarioActualizado;

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string contraseñaActualIngresada = txtContraseñaActual.Text;
            string nuevaContraseña = txtNuevaContraseña.Text;
            string confirmarContraseña = txtConfirmarContraseña.Text;

            using (var db = new GestionAnimalesDBEntities())
            {
                var usuarioEnBD = db.Usuarios.FirstOrDefault(u => u.UsuarioID == usuarioActual.UsuarioID);

                if (usuarioEnBD != null)
                {
                    // Validar cambio de contraseña solo si alguno de los campos está lleno
                    bool quiereCambiarContraseña = !string.IsNullOrWhiteSpace(contraseñaActualIngresada) ||
                                                   !string.IsNullOrWhiteSpace(nuevaContraseña) ||
                                                   !string.IsNullOrWhiteSpace(confirmarContraseña);

                    if (quiereCambiarContraseña)
                    {
                        // Validar que los 3 campos estén completos
                        if (string.IsNullOrWhiteSpace(contraseñaActualIngresada) ||
                            string.IsNullOrWhiteSpace(nuevaContraseña) ||
                            string.IsNullOrWhiteSpace(confirmarContraseña))
                        {
                            MessageBox.Show("Debe completar todos los campos de contraseña: Actual, Nueva y Confirmación.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Verificar si la confirmación coincide
                        if (nuevaContraseña != confirmarContraseña)
                        {
                            MessageBox.Show("La nueva contraseña y la confirmación no coinciden.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Verificar si la contraseña actual es correcta
                        string hashIngresado = EncriptarContraseña(contraseñaActualIngresada);

                        if (usuarioEnBD.Contraseña != hashIngresado)
                        {
                            MessageBox.Show("La contraseña actual no es correcta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Validar fortaleza de contraseña
                        if (!ValidarContraseñaFuerte(nuevaContraseña))
                        {
                            MessageBox.Show("La nueva contraseña no es lo suficientemente fuerte.\nDebe tener al menos 8 caracteres, incluyendo mayúsculas, minúsculas, números y símbolos.", "Contraseña débil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Si todo está bien, actualizar contraseña
                        usuarioEnBD.Contraseña = EncriptarContraseña(nuevaContraseña);
                    }

                    // Actualizar correo y dirección
                    usuarioEnBD.CorreoElectronico = txtCorreo.Text;
                    usuarioEnBD.Direccion = txtDireccion.Text;

                    // Guardar nueva foto de perfil si se cambió
                    if (picFotoPerfil.Image != null)
                    {
                        using (var ms = new MemoryStream())
                        {
                            picFotoPerfil.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            UsuarioDAL.GuardarFotoPerfil(usuarioActual.UsuarioID, ms.ToArray());
                        }
                    }

                    db.SaveChanges();

                    MessageBox.Show("Datos actualizados correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Actualizar la sesión y el formulario principal
                    SesionActual.ActualizarFotoPerfil();
                    SesionActual.UsuarioActual.FotoPerfil = UsuarioDAL.ObtenerFotoPerfil(usuarioActual.UsuarioID);
                    formularioPrincipal.ActualizarFotoPerfil();
                    formularioPrincipal.ActualizarNombreUsuario();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se encontró el usuario en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        

        private bool enModoEdicion = false;

        private void btnEditar_CheckedChanged(object sender, EventArgs e)
        {
            enModoEdicion = !enModoEdicion; // Alterna entre true y false

            EstablecerModoEdicion(enModoEdicion);

            if (enModoEdicion)
            {
                btnEditar.Text = "Cancelar";
            }
            else
            {
                btnEditar.Text = "Editar";

                txtContraseñaActual.Text = "";
                txtNuevaContraseña.Text = "";
                txtConfirmarContraseña.Text = "";
            }
        }

        private void btnCambiarPerfilUsuario_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imágenes|*.png;*.jpg;*.jpeg";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picFotoPerfil.Image = Image.FromFile(ofd.FileName);
                }
            }
        }
    }
    }
