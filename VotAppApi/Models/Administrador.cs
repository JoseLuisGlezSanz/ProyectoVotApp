using System;
using System.Collections.Generic;

namespace VotAppApi.Models;

public partial class Administrador
{
    public int IdAdministrador { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Contraseña { get; set; } = null!;

    public DateTime? FechaConsulta { get; set; }

    public byte FkidListaNominal { get; set; }

    public virtual ListaNominal FkidListaNominalNavigation { get; set; } = null!;
}
