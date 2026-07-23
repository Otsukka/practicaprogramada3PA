using System;
using System.Collections.Generic;

namespace ClaseEF.Models;

public partial class CITA
{
    public int Id { get; set; }

    public string NombreDeLaPersona { get; set; } = null!;

    public string Identificacion { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public DateTime FechaNacimiento { get; set; }

    public string Direccion { get; set; } = null!;

    public decimal MontoTotal { get; set; }

    public DateTime FechaDeLaCita { get; set; }

    public DateTime FechaDeRegistro { get; set; }

    public int IdServicio { get; set; }

    public string? UserId { get; set; }
}
