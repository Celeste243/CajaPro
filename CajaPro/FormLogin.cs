using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using CajaPro.Datos;
using CajaPro.Logica;

namespace CajaPro
{
    public partial class FormLogin : Form
    {
        private int intentosFallidos = 0;
        private const int MaxIntentos = 3;
        private string rolElegido = "";   // "dueno" (Administrador) o "cajero"

        // Paleta (la misma gama que usan tus otras pantallas)
        private readonly Color colorFondo = Color.FromArgb(70, 70, 70);
        private readonly Color colorTextoClaro = Color.White;
        private readonly Color colorTextoSuave = Color.FromArgb(200, 200, 200);
        private readonly Color colorAdmin = Color.FromArgb(70, 130, 180);       // azul (como Modificar)
        private readonly Color colorAdminHover = Color.FromArgb(55, 105, 145);
        private readonly Color colorCajero = Color.FromArgb(230, 145, 56);      // naranja
        private readonly Color colorCajeroHover = Color.FromArgb(196, 120, 40);
        private readonly Color colorIngresar = Color.FromArgb(60, 179, 113);    // verde (como Guardar)
        private readonly Color colorIngresarHover = Color.FromArgb(46, 148, 92);
        private readonly Color colorVolver = Color.FromArgb(120, 120, 120);
        private readonly Color colorVolverHover = Color.FromArgb(95, 95, 95);
        private readonly Color colorSalir = Color.FromArgb(205, 92, 92);        // rojo (como Eliminar)
        private readonly Color colorSalirHover = Color.FromArgb(178, 70, 70);

        // Controles que se crean por código
        private Label lblTitulo, lblSubtitulo, lblPregunta;
        private Label lblUsuarioTxt, lblClaveTxt;
        private Button btnAdmin, btnCajero, btnVolver;

        public FormLogin()
        {
            InitializeComponent();
            ConfigurarPantalla(); // se hace acá y no en el evento Load, así siempre se ejecuta
        }

        // Se deja vacío a propósito: por si el diseñador ya lo tiene enganchado, no da error
        private void FormLogin_Load(object sender, EventArgs e)
        {
        }

        // ==========================================
        // CONFIGURACIÓN INICIAL
        // ==========================================
        private void ConfigurarPantalla()
        {
            // Ventana
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "CajaPro - Iniciar sesión";
            this.BackColor = colorFondo;
            this.ClientSize = new Size(360, 410);

            // Campos: la contraseña se muestra como puntitos
            txtUsuario.MaxLength = 30;
            txtClave.MaxLength = 30;
            txtClave.UseSystemPasswordChar = true;

            // Reutilizamos las etiquetas "Usuario" y "Contraseña" del diseñador (si no están, se crean)
            foreach (Control c in this.Controls)
            {
                Label lbl = c as Label;
                if (lbl == null) continue;
                if (lbl.Text.StartsWith("Usuario")) lblUsuarioTxt = lbl;
                else if (lbl.Text.StartsWith("Contra")) lblClaveTxt = lbl;
            }
            if (lblUsuarioTxt == null) { lblUsuarioTxt = new Label(); lblUsuarioTxt.Text = "Usuario"; this.Controls.Add(lblUsuarioTxt); }
            if (lblClaveTxt == null) { lblClaveTxt = new Label(); lblClaveTxt.Text = "Contraseña"; this.Controls.Add(lblClaveTxt); }

            EstilizarEtiqueta(lblUsuarioTxt, 40, 130);
            EstilizarEtiqueta(lblClaveTxt, 40, 205);

            // Título, subtítulo y pregunta
            lblTitulo = CrearEtiquetaCentrada("CajaPro", new Font("Segoe UI", 28, FontStyle.Bold), colorTextoClaro, 25, 55);
            lblSubtitulo = CrearEtiquetaCentrada("Sistema de caja para PyMEs", new Font("Segoe UI", 10), colorTextoSuave, 80, 25);
            lblPregunta = CrearEtiquetaCentrada("¿Cómo querés ingresar?", new Font("Segoe UI", 12, FontStyle.Bold), colorTextoClaro, 125, 28);

            // Botones de rol
            btnAdmin = new Button();
            EstilizarBoton(btnAdmin, "Administrador", 40, 170, 280, 60, colorAdmin, colorAdminHover);
            btnAdmin.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.Controls.Add(btnAdmin);

            btnCajero = new Button();
            EstilizarBoton(btnCajero, "Cajero", 40, 245, 280, 60, colorCajero, colorCajeroHover);
            btnCajero.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.Controls.Add(btnCajero);

            // Botón Volver
            btnVolver = new Button();
            EstilizarBoton(btnVolver, "Volver", 40, 335, 135, 38, colorVolver, colorVolverHover);
            this.Controls.Add(btnVolver);

            // Cuadros de texto y botones del diseñador
            EstilizarTextBox(txtUsuario, 40, 155);
            EstilizarTextBox(txtClave, 40, 230);
            EstilizarBoton(btnIngresar, "Ingresar", 40, 280, 280, 44, colorIngresar, colorIngresarHover);
            EstilizarBoton(btnSalir, "Salir", 40, 350, 280, 38, colorSalir, colorSalirHover);

            // Eventos (se saca y se vuelve a poner para que nunca queden duplicados)
            btnAdmin.Click += btnAdmin_Click;
            btnCajero.Click += btnCajero_Click;
            btnVolver.Click += btnVolver_Click;
            btnIngresar.Click -= btnIngresar_Click;
            btnIngresar.Click += btnIngresar_Click;
            btnSalir.Click -= btnSalir_Click;
            btnSalir.Click += btnSalir_Click;

            MostrarPantallaRol();
        }

        // ==========================================
        // PANTALLAS: 1) ELEGIR ROL   2) USUARIO Y CONTRASEÑA
        // ==========================================
        private void MostrarPantallaRol()
        {
            rolElegido = "";
            intentosFallidos = 0;
            txtUsuario.Clear();
            txtClave.Clear();

            lblSubtitulo.Text = "Sistema de caja para PyMEs";

            lblPregunta.Visible = true;
            btnAdmin.Visible = true;
            btnCajero.Visible = true;

            lblUsuarioTxt.Visible = false;
            lblClaveTxt.Visible = false;
            txtUsuario.Visible = false;
            txtClave.Visible = false;
            btnIngresar.Visible = false;
            btnVolver.Visible = false;

            btnSalir.SetBounds(40, 350, 280, 38);

            this.AcceptButton = null;
            this.CancelButton = btnSalir; // Esc = Salir
        }

        private void MostrarPantallaLogin(string rol, string textoRol)
        {
            rolElegido = rol;
            intentosFallidos = 0;
            txtUsuario.Clear();
            txtClave.Clear();

            lblSubtitulo.Text = "Ingreso como " + textoRol;

            lblPregunta.Visible = false;
            btnAdmin.Visible = false;
            btnCajero.Visible = false;

            lblUsuarioTxt.Visible = true;
            lblClaveTxt.Visible = true;
            txtUsuario.Visible = true;
            txtClave.Visible = true;
            btnIngresar.Visible = true;
            btnVolver.Visible = true;

            btnVolver.SetBounds(40, 335, 135, 38);
            btnSalir.SetBounds(185, 335, 135, 38);

            this.AcceptButton = btnIngresar; // Enter = Ingresar
            this.CancelButton = btnVolver;   // Esc = Volver

            txtUsuario.Focus();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            MostrarPantallaLogin("dueno", "Administrador");
        }

        private void btnCajero_Click(object sender, EventArgs e)
        {
            MostrarPantallaLogin("cajero", "Cajero");
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            MostrarPantallaRol();
        }

        // ==========================================
        // ESTILO VISUAL
        // ==========================================
        private Label CrearEtiquetaCentrada(string texto, Font fuente, Color color, int y, int alto)
        {
            Label lbl = new Label();
            lbl.Text = texto;
            lbl.Font = fuente;
            lbl.ForeColor = color;
            lbl.BackColor = Color.Transparent;
            lbl.AutoSize = false;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.SetBounds(0, y, 360, alto);
            this.Controls.Add(lbl);
            return lbl;
        }

        private void EstilizarEtiqueta(Label lbl, int x, int y)
        {
            lbl.AutoSize = true;
            lbl.BackColor = Color.Transparent;
            lbl.ForeColor = colorTextoClaro;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl.Location = new Point(x, y);
        }

        private void btnIngresar_Click_1(object sender, EventArgs e)
        {

        }

        private void EstilizarTextBox(TextBox tb, int x, int y)
        {
            tb.Font = new Font("Segoe UI", 12);
            tb.BackColor = Color.White;
            tb.ForeColor = Color.FromArgb(40, 40, 40);
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.SetBounds(x, y, 280, 30);
        }

        private void EstilizarBoton(Button b, string texto, int x, int y, int ancho, int alto, Color normal, Color hover)
        {
            b.Text = texto;
            b.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            b.ForeColor = Color.White;
            b.BackColor = normal;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.FlatAppearance.MouseDownBackColor = hover;
            b.Cursor = Cursors.Hand;
            b.SetBounds(x, y, ancho, alto);
        }

        // ==========================================
        // LOGIN
        // ==========================================
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            if (rolElegido == "")
            {
                MessageBox.Show("Primero elija cómo quiere ingresar.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                MostrarPantallaRol();
                return;
            }

            if (usuario == "" || clave == "")
            {
                MessageBox.Show("Ingrese usuario y contraseña.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Conexion cn = new Conexion();
            try
            {
                // Además del usuario y la clave, el rol tiene que coincidir con el botón elegido.
                // LOWER(Rol) ignora mayúsculas/minúsculas, y el botón Administrador
                // acepta tanto el rol "dueno" como el rol "Administrador".
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT IdUsuario, Rol FROM Usuarios " +
                    "WHERE NombreUsuario = @Usuario AND Clave = @Clave AND Estado = 1 " +
                    "AND (LOWER(Rol) = @Rol OR (@Rol = 'dueno' AND LOWER(Rol) = 'administrador'))",
                    cn.AbrirConexion());
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@Clave", HashearClave(clave));
                cmd.Parameters.AddWithValue("@Rol", rolElegido.ToLower());

                using (MySqlDataReader lector = cmd.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        // Login correcto: guardamos quién es y qué rol tiene
                        Sesion.IdUsuario = Convert.ToInt32(lector["IdUsuario"]);
                        Sesion.Usuario = usuario;
                        Sesion.Rol = lector["Rol"].ToString();

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message, "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                cn.CerrarConexion();
            }

            // Si llegó acá: usuario, contraseña o rol incorrectos
            intentosFallidos++;
            if (intentosFallidos >= MaxIntentos)
            {
                MessageBox.Show("Superó el máximo de intentos. La aplicación se cerrará.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }

            MessageBox.Show("Usuario o contraseña incorrectos para este tipo de ingreso. Intentos restantes: " + (MaxIntentos - intentosFallidos),
                "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtClave.Clear();
            txtClave.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Convierte la clave en un hash SHA-256 (la base nunca guarda la clave real)
        private string HashearClave(string clave)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(clave));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2")); // hexadecimal en minúscula
                return sb.ToString();
            }
        }
    }
}