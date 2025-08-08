using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalScheduler.Entities   // ← usa tu mismo namespace raíz
{
    /// <summary>Rol simple para distinguir permisos.</summary>
    public enum Rol
    {
        Admin,
        Recepcion
    }

    /// <summary>Modelo de usuario para el login.</summary>
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public Rol Rol { get; set; }
    }
}

