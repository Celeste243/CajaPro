using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CajaPro.Logica;

namespace CajaPro
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                Sesion.VolverAlLogin = false;

                // 1) Primero aparece el login
                using (FormLogin login = new FormLogin())
                {
                    // Si cierra el login sin ingresar (Salir, Esc o 3 intentos fallidos), la aplicación termina
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                // 2) Login correcto: recién ahí se abre el sistema
                Application.Run(new Form1());

                // 3) Si cerró con "Cerrar sesión" vuelve al login; si cerró con "Salir", termina
                if (!Sesion.VolverAlLogin)
                    break;
            }
        }
    }
}