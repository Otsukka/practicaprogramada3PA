using ClaseEF.Data;
using ClaseEF.Models;
using ClaseEF.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClaseEF.Controllers;

[Authorize]
public class CitasController : Controller
{
    private readonly ClaseEfContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CitasController(ClaseEfContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    private bool EsAdministrador => User.IsInRole(Roles.Administrador);

    public async Task<IActionResult> Index()
    {
        var servicios = await _context.Servicios.ToDictionaryAsync(s => s.Id, s => s.Nombre);

        var citasQuery = _context.CITAs.AsQueryable();
        if (!EsAdministrador)
        {
            var userId = _userManager.GetUserId(User);
            citasQuery = citasQuery.Where(c => c.UserId == userId);
        }

        var model = await citasQuery
            .OrderByDescending(c => c.FechaDeLaCita)
            .Select(c => new CitaListItemViewModel
            {
                Cita = c
            })
            .ToListAsync();

        foreach (var item in model)
        {
            item.NombreServicio = servicios.TryGetValue(item.Cita.IdServicio, out var nombre)
                ? nombre
                : "Sin servicio";
        }

        return View(model);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cita = await _context.CITAs.FirstOrDefaultAsync(m => m.Id == id);
        if (cita is null)
        {
            return NotFound();
        }

        if (!PuedeAcceder(cita))
        {
            return Forbid();
        }

        return View(await BuildDetailsViewModelAsync(cita));
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildViewModelAsync(new CITA
        {
            FechaNacimiento = DateTime.Today.AddYears(-18),
            FechaDeLaCita = DateTime.Now.AddDays(1),
            FechaDeRegistro = DateTime.Now
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CitaFormViewModel viewModel)
    {
        if (!await _context.Servicios.AnyAsync())
        {
            ModelState.AddModelError("Cita.IdServicio", "Primero crea al menos un servicio.");
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildViewModelAsync(viewModel.Cita));
        }

        viewModel.Cita.FechaDeRegistro = DateTime.Now;
        viewModel.Cita.UserId = EsAdministrador ? null : _userManager.GetUserId(User);
        _context.Add(viewModel.Cita);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Cita creada con Entity Framework.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cita = await _context.CITAs.FindAsync(id);
        if (cita is null)
        {
            return NotFound();
        }

        return View(await BuildViewModelAsync(cita));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Edit(int id, CitaFormViewModel viewModel)
    {
        if (id != viewModel.Cita.Id)
        {
            return NotFound();
        }

        var citaDb = await _context.CITAs.FindAsync(id);
        if (citaDb is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildViewModelAsync(viewModel.Cita));
        }

        citaDb.NombreDeLaPersona = viewModel.Cita.NombreDeLaPersona;
        citaDb.Identificacion = viewModel.Cita.Identificacion;
        citaDb.Telefono = viewModel.Cita.Telefono;
        citaDb.Correo = viewModel.Cita.Correo;
        citaDb.FechaNacimiento = viewModel.Cita.FechaNacimiento;
        citaDb.Direccion = viewModel.Cita.Direccion;
        citaDb.MontoTotal = viewModel.Cita.MontoTotal;
        citaDb.FechaDeLaCita = viewModel.Cita.FechaDeLaCita;
        citaDb.IdServicio = viewModel.Cita.IdServicio;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Cita actualizada con Entity Framework.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cita = await _context.CITAs.FirstOrDefaultAsync(m => m.Id == id);
        if (cita is null)
        {
            return NotFound();
        }

        return View(await BuildDetailsViewModelAsync(cita));
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cita = await _context.CITAs.FindAsync(id);
        if (cita is not null)
        {
            _context.CITAs.Remove(cita);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Cita eliminada con Entity Framework.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool PuedeAcceder(CITA cita)
    {
        return EsAdministrador || cita.UserId == _userManager.GetUserId(User);
    }

    private async Task<CitaFormViewModel> BuildViewModelAsync(CITA cita)
    {
        return new CitaFormViewModel
        {
            Cita = cita,
            Servicios = await _context.Servicios
                .OrderBy(s => s.Nombre)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.Nombre} | Monto: {s.Monto:C}"
                })
                .ToListAsync()
        };
    }

    private async Task<CitaDetailsViewModel> BuildDetailsViewModelAsync(CITA cita)
    {
        var servicio = await _context.Servicios
            .Where(s => s.Id == cita.IdServicio)
            .Select(s => s.Nombre)
            .FirstOrDefaultAsync() ?? "Sin servicio";

        return new CitaDetailsViewModel
        {
            Cita = cita,
            NombreServicio = servicio
        };
    }
}
