using ClaseEF.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClaseEF.ViewModels;

public class CitaFormViewModel
{
    public CITA Cita { get; set; } = new();

    public List<SelectListItem> Servicios { get; set; } = [];
}
