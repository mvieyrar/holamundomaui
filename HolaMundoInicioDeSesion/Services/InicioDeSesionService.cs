using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HolaMundoInicioDeSesion.Services
{
    public class InicioDeSesionService
    {
        public bool IniciarSesion(string usuario, string contrasena)
        {
            // Lógica simple de autenticación para demostración
            if (usuario == "admin" && contrasena == "password")
            {
                return true; // Inicio de sesión exitoso
            }
            return false; // Inicio de sesión fallido
        }
    }
}
