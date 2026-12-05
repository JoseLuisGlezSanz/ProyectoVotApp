using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace VotAppApi.Models
{
    public class LoginAdministradoresDTO
    {
        public string Correo { get; set; } = string.Empty;

        public string Contraseña { get; set; } = string.Empty;
    }
}