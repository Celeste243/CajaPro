using System;

namespace CajaPro.Logica
{
    // Guarda quién inició sesión mientras la aplicación está abierta
    public static class Sesion
    {
        public static int IdUsuario { get; set; }
        public static string Usuario { get; set; }
        public static string Rol { get; set; }   // "dueno", "Administrador" o "Cajero"

        // Se pone en true cuando el usuario toca "Cerrar sesión" (para volver al login sin cerrar el programa)
        public static bool VolverAlLogin { get; set; }

        // Es dueño si el rol es "dueno" o "Administrador" (sin importar mayúsculas)
        public static bool EsDueno
        {
            get
            {
                return string.Equals(Rol, "dueno", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Rol, "Administrador", StringComparison.OrdinalIgnoreCase);
            }
        }

        // Es cajero si el rol es "cajero" (sin importar mayúsculas)
        public static bool EsCajero
        {
            get
            {
                return string.Equals(Rol, "cajero", StringComparison.OrdinalIgnoreCase);
            }
        }

        public static void CerrarSesion()
        {
            IdUsuario = 0;
            Usuario = null;
            Rol = null;
        }
    }
}