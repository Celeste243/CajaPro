using CajaPro.Datos;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace CajaPro
{
    public partial class FormUsuarios : Form
    {
        // Paleta (mismos tonos que el resto de CajaPro)
        private readonly Color colorMarino = Color.FromArgb(25, 25, 112);
        private readonly Color colorFondo = Color.FromArgb(235, 237, 240);
        private readonly Color colorAzul = Color.FromArgb(70, 130, 180);
        private readonly Color colorNaranja = Color.FromArgb(232, 145, 58);
        private readonly Color colorRojo = Color.FromArgb(205, 92, 92);
        private readonly Color colorTexto = Color.FromArgb(50, 50, 50);

        public FormUsuarios()
        {
            InitializeComponent();
        }

        private void FormUsuarios_Load(object sender, EventArgs e)
        {
            AplicarEstilo();
            cboRol.SelectedIndex = 0;
            CargarUsuarios();
        }

        // ==========================================
        // ESTILO VISUAL
        // ==========================================
        private void AplicarEstilo()
        {
            this.BackColor = colorFondo;
            this.Font = new Font("Segoe UI", 10F);

            // Encabezado
            Panel pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 70;
            pnlHeader.BackColor = colorMarino;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Gestión de usuarios";
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(30, 10);
            pnlHeader.Controls.Add(lblTitulo);

            Label lblSub = new Label();
            lblSub.Text = "Alta y baja de usuarios del sistema (solo Administrador)";
            lblSub.ForeColor = Color.Gainsboro;
            lblSub.Font = new Font("Segoe UI", 9.5F);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(33, 43);
            pnlHeader.Controls.Add(lblSub);

            this.Controls.Add(pnlHeader);

            // Etiquetas
            EstiloEtiqueta(lblUsuario, 40, 95);
            EstiloEtiqueta(lblClave, 320, 95);
            EstiloEtiqueta(lblRol, 600, 95);

            // Campos
            EstiloCampo(txtUsuario, 40, 122);
            EstiloCampo(txtClave, 320, 122);
            txtClave.UseSystemPasswordChar = true;

            cboRol.Font = new Font("Segoe UI", 11F);
            cboRol.Width = 240;
            cboRol.Location = new Point(600, 122);
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;

            // Botones
            EstiloBoton(btnGuardar, "Guardar", colorAzul, 40, 180);
            EstiloBoton(btnNuevo, "Nuevo", colorNaranja, 190, 180);
            EstiloBoton(btnEliminar, "Dar de baja", colorRojo, 340, 180);

            // Grilla
            dgvUsuarios.Location = new Point(40, 245);
            dgvUsuarios.Size = new Size(this.ClientSize.Width - 80, this.ClientSize.Height - 285);
            dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsuarios.BackgroundColor = Color.White;
            dgvUsuarios.BorderStyle = BorderStyle.None;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.RowTemplate.Height = 34;
            dgvUsuarios.GridColor = Color.Gainsboro;
            dgvUsuarios.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvUsuarios.EnableHeadersVisualStyles = false;
            dgvUsuarios.ColumnHeadersHeight = 40;
            dgvUsuarios.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = colorMarino;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.SelectionBackColor = colorMarino;

            dgvUsuarios.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F);
            dgvUsuarios.DefaultCellStyle.ForeColor = colorTexto;
            dgvUsuarios.DefaultCellStyle.SelectionBackColor = colorAzul;
            dgvUsuarios.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvUsuarios.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
        }

        private void EstiloEtiqueta(Label lbl, int x, int y)
        {
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl.ForeColor = colorMarino;
            lbl.Location = new Point(x, y);
        }

        private void EstiloCampo(TextBox txt, int x, int y)
        {
            txt.Font = new Font("Segoe UI", 11F);
            txt.Width = 240;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Location = new Point(x, y);
        }

        private void EstiloBoton(Button btn, string texto, Color color, int x, int y)
        {
            btn.Text = texto;
            btn.Size = new Size(135, 42);
            btn.Location = new Point(x, y);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(color, 0.1f);
            btn.Cursor = Cursors.Hand;
        }

        // ==========================================
        // LÓGICA
        // ==========================================
        private string Hashear(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private void CargarUsuarios()
        {
            Conexion db = new Conexion();
            try
            {
                MySqlConnection cn = db.AbrirConexion();
                MySqlDataAdapter da = new MySqlDataAdapter(
                    @"SELECT IdUsuario, NombreUsuario AS Usuario, Rol,
                             IF(Estado = 1, 'Activo', 'Inactivo') AS Estado
                      FROM Usuarios", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUsuarios.DataSource = dt;
                dgvUsuarios.Columns["IdUsuario"].Visible = false;
            }
            finally
            {
                db.CerrarConexion();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            if (usuario.Length < 3)
            {
                MessageBox.Show("El usuario debe tener al menos 3 caracteres.");
                return;
            }
            if (clave.Length < 4)
            {
                MessageBox.Show("La clave debe tener al menos 4 caracteres.");
                return;
            }

            Conexion db = new Conexion();
            try
            {
                MySqlConnection cn = db.AbrirConexion();
                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO Usuarios (NombreUsuario, Clave, Rol) VALUES (@u, @c, @r)", cn);
                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@c", Hashear(clave));
                cmd.Parameters.AddWithValue("@r", cboRol.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Usuario creado correctamente.");
                btnNuevo_Click(sender, e);
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Ya existe un usuario con ese nombre.");
            }
            finally
            {
                db.CerrarConexion();
            }
            CargarUsuarios();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtClave.Clear();
            cboRol.SelectedIndex = 0;
            txtUsuario.Focus();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdUsuario"].Value);
            string usuario = dgvUsuarios.CurrentRow.Cells["Usuario"].Value.ToString();

            if (usuario == "admin")
            {
                MessageBox.Show("No se puede dar de baja al administrador principal.");
                return;
            }

            if (MessageBox.Show("¿Dar de baja al usuario " + usuario + "?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            Conexion db = new Conexion();
            try
            {
                MySqlConnection cn = db.AbrirConexion();
                MySqlCommand cmd = new MySqlCommand(
                    "UPDATE Usuarios SET Estado = 0 WHERE IdUsuario = @id", cn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                db.CerrarConexion();
            }
            CargarUsuarios();
        }
    }
}