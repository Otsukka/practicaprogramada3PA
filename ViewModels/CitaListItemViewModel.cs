using ClaseEF.Models;

namespace ClaseEF.ViewModels;

public class CitaListItemViewModel
{
    public CITA Cita { get; set; } = new();

    public string NombreServicio { get; set; } = "Sin servicio";
}
