using ClaseEF.Data;
using ClaseEF.Models;
using ClaseEF.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClaseEF.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class PacientesController : Controller
{
    private readonly ClaseEfContext _context;

    public PacientesController(ClaseEfContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Pacientes.OrderBy(p => p.Nombre).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var paciente = await _context.Pacientes.FirstOrDefaultAsync(m => m.Id == id);
        if (paciente is null)
        {
            return NotFound();
        }

        return View(paciente);
    }

    public IActionResult Create()
    {
        return View(new PacienteFormViewModel
        {
            Paciente = new Paciente
            {
                FechaNacimiento = DateTime.Today.AddYears(-18),
                FechaDeRegistro = DateTime.Now
            }
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PacienteFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        viewModel.Paciente.FechaDeRegistro = DateTime.Now;
        _context.Add(viewModel.Paciente);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Paciente creado con Entity Framework.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente is null)
        {
            return NotFound();
        }

        return View(new PacienteFormViewModel { Paciente = paciente });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PacienteFormViewModel viewModel)
    {
        if (id != viewModel.Paciente.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var pacienteDb = await _context.Pacientes.FindAsync(id);
        if (pacienteDb is null)
        {
            return NotFound();
        }

        pacienteDb.Nombre        = viewModel.Paciente.Nombre;
        pacienteDb.Identificacion = viewModel.Paciente.Identificacion;
        pacienteDb.Telefono      = viewModel.Paciente.Telefono;
        pacienteDb.Correo        = viewModel.Paciente.Correo;
        pacienteDb.FechaNacimiento = viewModel.Paciente.FechaNacimiento;
        pacienteDb.Direccion     = viewModel.Paciente.Direccion;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Paciente actualizado con Entity Framework.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var paciente = await _context.Pacientes.FirstOrDefaultAsync(m => m.Id == id);
        if (paciente is null)
        {
            return NotFound();
        }

        return View(paciente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente is not null)
        {
            _context.Pacientes.Remove(paciente);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Paciente eliminado con Entity Framework.";
        }

        return RedirectToAction(nameof(Index));
    }
}
