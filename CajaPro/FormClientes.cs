using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using CajaPro.Datos;
using CajaPro.Logica;

namespace CajaPro
{
    public partial class FormClientes : Form
    {
        // DNI reservado para el cliente "Consumidor Final"
        private const string DniConsumidorFinal = "00000000";

        public FormClientes()
        {
            InitializeComponent();
        }

        private void FormClientes_Load(object sender, EventArgs e)
        {
            txtIDCliente.ReadOnly = true; // el ID lo numera la base
            if (!Sesion.EsDueno) btnBaja.Visible = false; // solo el administrador da de baja clientes
            dgvClientes.CellClick += dgvClientes_CellClick;

            // Validaciones al escribir
            txtNombre.KeyPress += SoloLetras_KeyPress;
            txtDNI.KeyPress += SoloNumeros_KeyPress;
            textBox1.KeyPress += SoloNumeros_KeyPress; // teléfono
            txtDNI.MaxLength = 8;

            RefrescarTabla();
        }

        // ==========================================
        // VALIDACIONES
        // ==========================================

        // Nombre: solo letras y espacios
        private void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        // DNI y teléfono: solo números
        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // Validación final al guardar (agarra también el texto pegado con Ctrl+V)
        private bool DatosValidos(string nombre, string dni, string tel, string email)
        {
            foreach (char c in nombre)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    MessageBox.Show("El nombre solo puede contener letras.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return false;
                }
            }

            bool dniSoloNumeros = true;
            foreach (char c in dni)
            {
                if (!char.IsDigit(c)) dniSoloNumeros = false;
            }
            if (!dniSoloNumeros || dni.Length < 7 || dni.Length > 8)
            {
                MessageBox.Show("El DNI debe tener 7 u 8 números.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDNI.Focus();
                return false;
            }

            if (tel != "")
            {
                bool telSoloNumeros = true;
                foreach (char c in tel)
                {
                    if (!char.IsDigit(c)) telSoloNumeros = false;
                }
                if (!telSoloNumeros || tel.Length < 8 || tel.Length > 15)
                {
                    MessageBox.Show("El teléfono debe tener entre 8 y 15 números.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox1.Focus();
                    return false;
                }
            }

            if (email != "")
            {
                try
                {
                    var m = new System.Net.Mail.MailAddress(email);
                }
                catch
                {
                    MessageBox.Show("El email no tiene un formato válido.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox2.Focus();
                    return false;
                }
            }

            return true;
        }

        // ==========================================
        // TABLA
        // ==========================================
        private void RefrescarTabla()
        {
            dgvClientes.Rows.Clear();
            Conexion cn = new Conexion();
            try
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT IdCliente, Nombre, DNI, Estado, Telefono, Email FROM Clientes ORDER BY Nombre",
                    cn.AbrirConexion());

                using (MySqlDataReader lector = cmd.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        string estado = Convert.ToBoolean(lector["Estado"]) ? "Activo" : "Suspendido (Baja Lógica)";
                        dgvClientes.Rows.Add(
                            lector["IdCliente"],
                            lector["Nombre"].ToString().Trim(),
                            lector["DNI"],
                            estado,
                            lector["Telefono"],
                            lector["Email"]);
                    }
                }
            }
            finally
            {
                cn.CerrarConexion();
            }
        }

        // ¿Este cliente es el Consumidor Final?
        private bool EsConsumidorFinal(MySqlConnection con, int idCliente)
        {
            MySqlCommand cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM Clientes WHERE IdCliente = @Id AND DNI = @Dni", con);
            cmd.Parameters.AddWithValue("@Id", idCliente);
            cmd.Parameters.AddWithValue("@Dni", DniConsumidorFinal);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        // ==========================================
        // ALTA / MODIFICACIÓN DE CLIENTE
        // ==========================================
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string dni = txtDNI.Text.Trim();

            if (nombre == "" || dni == "")
            {
                MessageBox.Show("El nombre y el DNI son obligatorios.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar tipo de dato y formato antes de tocar la base
            if (!DatosValidos(nombre, dni, textBox1.Text.Trim(), textBox2.Text.Trim()))
                return;

            if (dni == DniConsumidorFinal)
            {
                MessageBox.Show("El DNI 00000000 está reservado para Consumidor Final.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // Si el cuadro ID tiene número, estamos modificando; si está vacío, es uno nuevo
            bool esEdicion = int.TryParse(txtIDCliente.Text, out int id);
            if (!esEdicion) id = 0;

            Conexion cn = new Conexion();
            try
            {
                MySqlConnection con = cn.AbrirConexion();

                if (esEdicion && EsConsumidorFinal(con, id))
                {
                    MessageBox.Show("No se puede modificar al Consumidor Final.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                // El DNI no puede estar repetido en otro cliente
                MySqlCommand cmdDni = new MySqlCommand(
                    "SELECT COUNT(*) FROM Clientes WHERE DNI = @Dni AND IdCliente <> @Id", con);
                cmdDni.Parameters.AddWithValue("@Dni", dni);
                cmdDni.Parameters.AddWithValue("@Id", id);
                if (Convert.ToInt32(cmdDni.ExecuteScalar()) > 0)
                {
                    MessageBox.Show("Ya existe otro cliente con ese DNI.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sql = esEdicion
                    ? "UPDATE Clientes SET Nombre=@Nombre, DNI=@Dni, Telefono=@Tel, Email=@Email, Estado=1 WHERE IdCliente=@Id"
                    : "INSERT INTO Clientes (Nombre, DNI, Telefono, Email, Estado) VALUES (@Nombre,@Dni,@Tel,@Email,1)";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Dni", dni);
                cmd.Parameters.AddWithValue("@Tel", textBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", textBox2.Text.Trim());

                if (esEdicion) cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();

                MessageBox.Show(esEdicion ? "¡Datos del cliente actualizados!" : "¡Nuevo cliente registrado con éxito!",
                    "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
                RefrescarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.CerrarConexion();
            }
        }

        // ==========================================
        // BAJA (LÓGICA SI TIENE VENTAS, FÍSICA SI NO)
        // ==========================================
        private void btnBaja_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIDCliente.Text, out int id))
            {
                MessageBox.Show("Tocá primero un cliente de la tabla.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Conexion cn = new Conexion();
            try
            {
                MySqlConnection con = cn.AbrirConexion();

                if (EsConsumidorFinal(con, id))
                {
                    MessageBox.Show("No se puede dar de baja al Consumidor Final.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                MySqlCommand cmdVentas = new MySqlCommand(
                    "SELECT COUNT(*) FROM Ventas WHERE IdCliente = @Id", con);
                cmdVentas.Parameters.AddWithValue("@Id", id);
                bool tieneVentas = Convert.ToInt32(cmdVentas.ExecuteScalar()) > 0;

                if (tieneVentas)
                {
                    MySqlCommand cmdBaja = new MySqlCommand(
                        "UPDATE Clientes SET Estado = 0 WHERE IdCliente = @Id", con);
                    cmdBaja.Parameters.AddWithValue("@Id", id);
                    cmdBaja.ExecuteNonQuery();
                    MessageBox.Show("El cliente registra compras. Se aplicó una BAJA LÓGICA.", "CajaPro - Integridad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MySqlCommand cmdBorrar = new MySqlCommand(
                        "DELETE FROM Clientes WHERE IdCliente = @Id", con);
                    cmdBorrar.Parameters.AddWithValue("@Id", id);
                    cmdBorrar.ExecuteNonQuery();
                    MessageBox.Show("Cliente eliminado.", "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpiarCampos();
                RefrescarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar baja: " + ex.Message, "CajaPro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.CerrarConexion();
            }
        }

        private void LimpiarCampos()
        {
            txtIDCliente.Clear();
            txtNombre.Clear();
            txtDNI.Clear();
            textBox1.Clear();
            textBox2.Clear();
            txtNombre.Focus();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvClientes.Rows[e.RowIndex];
                txtIDCliente.Text = row.Cells[0].Value?.ToString();
                txtNombre.Text = row.Cells[1].Value?.ToString();
                txtDNI.Text = row.Cells[2].Value?.ToString();
                textBox1.Text = row.Cells[4].Value?.ToString();
                textBox2.Text = row.Cells[5].Value?.ToString();
            }
        }

        // ========================================================
        // PUENTES PARA EL DISEÑADOR (los botones del formulario
        // están conectados a estos nombres, así que se mantienen)
        // ========================================================
        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            btnGuardar_Click(sender, e);
        }

        private void btnBaja_Click_1(object sender, EventArgs e)
        {
            btnBaja_Click(sender, e);
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvClientes_CellClick(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}