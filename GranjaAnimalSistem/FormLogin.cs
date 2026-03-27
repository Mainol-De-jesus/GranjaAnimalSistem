using DALL;
using DALL.Models;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        public int usuarioActualID;
        int intentosFallidos = 0;
        int tiempoBloqueo = 30; // en segundos
        Timer timerBloqueo;


        // Función para encriptar contraseña con SHA256
        private string EncriptarContraseña(string contraseña)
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

        private void TimerBloqueo_Tick(object sender, EventArgs e)
        {
            tiempoBloqueo--;

            if (tiempoBloqueo <= 0)
            {
                timerBloqueo.Stop();
                btnAcceder.Enabled = true;
                intentosFallidos = 0;
                MessageBox.Show("Ya puedes intentar iniciar sesión de nuevo.", "Desbloqueado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void FormLogin_Load(object sender, EventArgs e)
        {
            timerBloqueo = new Timer();
            timerBloqueo.Interval = 1000; // 1 segundo
            timerBloqueo.Tick += TimerBloqueo_Tick;

            textContraseña.PasswordChar = '*';
            textContraseña.UseSystemPasswordChar = false;

        }

        private async void btnAcceder_Click_1(object sender, EventArgs e)
        {
            string usuario = textUsuario.Text.Trim();
            string contraseña = textContraseña.Text.Trim();

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contraseña))
            {
                MessageBox.Show("Debe ingresar usuario y contraseña", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Encriptar contraseña
            string contraseñaEncriptada = EncriptarContraseña(contraseña);

            // Verificar usuario y cargar objeto completo (incluyendo Rol)
            var usuarioAutenticado = db.Usuarios
                .Include("Rol")
                .FirstOrDefault(u => u.CorreoElectronico == usuario);

            if (usuarioAutenticado != null)
            {
                if (usuarioAutenticado.Bloqueado)
                {
                    MessageBox.Show("Su cuenta está bloqueada. Contacte a un administrador.", "Cuenta Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                if (usuarioAutenticado.Contraseña == contraseñaEncriptada)
                {
                    intentosFallidos = 0; // Reset local

                    // Reset intentos en base de datos
                    usuarioAutenticado.IntentosFallidos = 0;
                    db.SaveChanges();

                    SesionActual.UsuarioActual = usuarioAutenticado;
                    SesionActual.ActualizarFotoPerfil();

                    int usuarioActualID = usuarioAutenticado.UsuarioID;
                    string rolUsuario = usuarioAutenticado.Rol?.Nombre;

                    this.Hide();
                    FormularioPrincipal menuForm = new FormularioPrincipal(usuarioActualID, rolUsuario);
                    menuForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    usuarioAutenticado.IntentosFallidos += 1;

                    if (usuarioAutenticado.IntentosFallidos >= 4)
                    {
                        usuarioAutenticado.Bloqueado = true;
                        db.SaveChanges();

                        MessageBox.Show("Su cuenta ha sido bloqueada tras múltiples intentos fallidos.\nContacte a un administrador.", "Cuenta Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                    else
                    {
                        db.SaveChanges();
                        MessageBox.Show($"Contraseña incorrecta. Intento {usuarioAutenticado.IntentosFallidos} de 4.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Usuario no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
