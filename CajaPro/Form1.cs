using CajaPro.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CajaPro.Logica;
using MySql.Data.MySqlClient;

namespace CajaPro
{
    public partial class Form1 : Form
    {
        // Botones que se crean por código (no hace falta ponerlos en el diseñador)
        private Button btnCerrarSesion;
        private Button btnUsuarios;

        public Form1()
        {
            InitializeComponent();
        }

        // ==========================================
        // BOTÓN CERRAR SESIÓN
        // ==========================================
        private void CrearBotonCerrarSesion()
        {
            btnCerrarSesion = new Button();
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.Width = button5.Width;   // mismo ancho que el botón más ancho del menú
            btnCerrarSesion.Height = button6.Height;
            btnCerrarSesion.Font = button6.Font;
            btnCerrarSesion.ForeColor = button6.ForeColor;
            btnCerrarSesion.BackColor = button6.BackColor;
            btnCerrarSesion.FlatStyle = button6.FlatStyle;
            btnCerrarSesion.FlatAppearance.BorderSize = button6.FlatAppearance.BorderSize;
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.Left = button6.Left;
            btnCerrarSesion.Top = button6.Top;
            btnCerrarSesion.Click += btnCerrarSesion_Click;

            button6.Parent.Controls.Add(btnCerrarSesion);
            btnCerrarSesion.BringToFront();

            // Salir baja un lugar y Cerrar sesión queda justo arriba
            button6.Top = button6.Top + button6.Height + 6;
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Querés cerrar la sesión de " + Sesion.Usuario + "?",
                "CajaPro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            Sesion.CerrarSesion();
            Sesion.VolverAlLogin = true; // Program.cs ve esto y vuelve a mostrar el login
            this.Close();
        }

        // ==========================================
        // BOTÓN USUARIOS (solo el Administrador)
        // ==========================================
        private void CrearBotonUsuarios()
        {
            btnUsuarios = new Button();
            btnUsuarios.Text = "Usuarios";
            btnUsuarios.Width = btnCerrarSesion.Width;
            btnUsuarios.Height = btnCerrarSesion.Height;
            btnUsuarios.Font = btnCerrarSesion.Font;
            btnUsuarios.ForeColor = btnCerrarSesion.ForeColor;
            btnUsuarios.BackColor = btnCerrarSesion.BackColor;
            btnUsuarios.FlatStyle = btnCerrarSesion.FlatStyle;
            btnUsuarios.FlatAppearance.BorderSize = btnCerrarSesion.FlatAppearance.BorderSize;
            btnUsuarios.Cursor = Cursors.Hand;
            btnUsuarios.Left = btnCerrarSesion.Left;
            btnUsuarios.Top = btnCerrarSesion.Top;
            btnUsuarios.Click += btnUsuarios_Click;

            btnCerrarSesion.Parent.Controls.Add(btnUsuarios);
            btnUsuarios.BringToFront();

            // Cerrar sesión y Salir bajan un lugar
            int desplazamiento = btnUsuarios.Height + 6;
            btnCerrarSesion.Top += desplazamiento;
            button6.Top += desplazamiento;
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            if (!Sesion.EsDueno) { SinPermiso(); return; }

            new FormUsuarios().ShowDialog();
        }

        // ==========================================
        // PERMISOS SEGÚN EL ROL DEL USUARIO LOGUEADO
        // ==========================================
        private void AplicarPermisos()
        {
            // Mostrar en la barra de título quién está usando el sistema
            string rol = Sesion.EsDueno ? "Administrador" : "Cajero";
            this.Text = "CajaPro - " + Sesion.Usuario + " (" + rol + ")";

            // El administrador ve todo, no hay nada que ocultar
            if (Sesion.EsDueno) return;

            // CAJERO: solo Clientes, Nueva venta, Cerrar sesión y Salir
            int yInicio = button4.Top;   // posición donde estaba el botón Dashboard
            button4.Visible = false;     // Dashboard
            button3.Visible = false;     // Productos
            button5.Visible = false;     // Ventas del día

            // Reacomodamos los botones que quedan para que no queden huecos
            Button[] visibles = { button2, button1, btnCerrarSesion, button6 };
            int y = yInicio;
            foreach (Button b in visibles)
            {
                b.Top = y;
                y += b.Height + 6;
            }
        }

        private void SinPermiso()
        {
            MessageBox.Show("No tiene permiso para acceder a esta sección.",
                "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void nuevaVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormVenta ventanaVenta = new FormVenta();
            ventanaVenta.MdiParent = this;
            ventanaVenta.Show();
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!Sesion.EsDueno) { SinPermiso(); return; }

            FormProductos ventanaProd = new FormProductos();
            ventanaProd.MdiParent = this;
            ventanaProd.Show();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormClientes ventanaCli = new FormClientes();
            ventanaCli.MdiParent = this;
            ventanaCli.Show();
        }

        private void AbrirFormInPanel(Form formHijo)
        {
            // Escondemos el dashboard (no lo borramos, para poder volver)
            panel1.Visible = false;

            // Quitamos la pantalla anterior, sin tocar el dashboard
            if (this.panelContenedor.Tag is Form anterior)
            {
                this.panelContenedor.Controls.Remove(anterior);
                anterior.Dispose();
            }

            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;

            this.panelContenedor.Controls.Add(formHijo);
            this.panelContenedor.Tag = formHijo;
            formHijo.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FormVenta());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FormClientes());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!Sesion.EsDueno) { SinPermiso(); return; }

            AbrirFormInPanel(new FormProductos());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!Sesion.EsDueno) { SinPermiso(); return; }

            // Volver al dashboard: cerramos la pantalla abierta y mostramos el panel
            if (this.panelContenedor.Tag is Form abierto)
            {
                this.panelContenedor.Controls.Remove(abierto);
                abierto.Dispose();
                this.panelContenedor.Tag = null;
            }
            panel1.Visible = true;
            CargarDashboard();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CrearBotonCerrarSesion();
            if (Sesion.EsDueno) CrearBotonUsuarios();
            AplicarPermisos();

            if (Sesion.EsDueno)
            {
                CargarDashboard();
            }
            else
            {
                // El cajero no ve el dashboard (tiene totales de ventas): arranca directo en Nueva venta
                AbrirFormInPanel(new FormVenta());
            }
        }

        private void CargarDashboard()
        {
            DateTime desde = DateTime.Today.ToUniversalTime();
            DateTime hasta = DateTime.Today.AddDays(1).ToUniversalTime();
            const int umbralStockBajo = 5;

            Conexion cn = new Conexion();
            try
            {
                MySqlConnection con = cn.AbrirConexion();

                label5.Text = Escalar(con,
                    "SELECT COUNT(*) FROM Clientes WHERE Estado = 1 AND DNI <> '00000000'",
                    desde, hasta).ToString();

                label6.Text = Escalar(con,
                    "SELECT COUNT(*) FROM Productos WHERE Estado = 1",
                    desde, hasta).ToString();

                label8.Text = Convert.ToDecimal(Escalar(con,
                    "SELECT COALESCE(SUM(Total), 0) FROM Ventas WHERE Fecha >= @desde AND Fecha < @hasta",
                    desde, hasta)).ToString("C2");

                label10.Text = Escalar(con,
                    "SELECT COUNT(*) FROM Productos WHERE Estado = 1 AND Stock <= " + umbralStockBajo,
                    desde, hasta).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar el dashboard: " + ex.Message,
                    "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.CerrarConexion();
            }
        }

        private object Escalar(MySqlConnection con, string sql, DateTime desde, DateTime hasta)
        {
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@desde", desde);
            cmd.Parameters.AddWithValue("@hasta", hasta);
            return cmd.ExecuteScalar();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!Sesion.EsDueno) { SinPermiso(); return; }

            new FormResumen().ShowDialog();
            CargarDashboard();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Seguro que querés salir de CajaPro?",
                "CajaPro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
                Application.Exit();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblHora.Text = DateTime.Now.ToString("HH:mm");
        }
    }
}