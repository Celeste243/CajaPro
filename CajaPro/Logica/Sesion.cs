namespace CajaPro.Logica
{
    // Guarda quién inició sesión mientras la aplicación está abierta
    public static class Sesion
    {
        public static int IdUsuario { get; set; }
        public static string Usuario { get; set; }
        public static string Rol { get; set; }   // "dueno" (Administrador) o "cajero"

        // Se pone en true cuando el usuario toca "Cerrar sesión" (para volver al login sin cerrar el programa)
        public static bool VolverAlLogin { get; set; }

        public static bool EsDueno
        {
            get { return Rol == "dueno"; }
        }

        public static bool EsCajero
        {
            get { return Rol == "cajero"; }
        }

        public static void CerrarSesion()
        {
            IdUsuario = 0;
            Usuario = null;
            Rol = null;
        }
    }
}