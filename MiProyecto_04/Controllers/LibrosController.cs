using Microsoft.AspNetCore.Mvc;
using MiProyecto_04.Data;
using MiProyecto_04.Models;
using MiProyecto_04.Application;


namespace MiProyecto_04.Controllers;

public class LibrosController : Controller
{
    private readonly LibrosContext _context;

    public LibrosController(IConfiguration config)
    {
        _context = new LibrosContext(config.GetConnectionString("DefaultConnection")!);
    }

    public IActionResult Index() => View(_context.List());

    public IActionResult Details(Guid id) => View(_context.Details(id));

    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Im253e04libro libro, IFormFile? file)
    {
        libro.Id = Guid.NewGuid();
        if (file != null)
            libro.Foto = FileConverterService.ConvertToBase64(file.OpenReadStream());
        _context.Create(libro);
        return RedirectToAction("Index");
    }

    public IActionResult Edit(Guid id) => View(_context.Details(id));

    [HttpPost]
    public IActionResult Edit(Im253e04libro libro, IFormFile? file)
    {
        if (file != null)
            libro.Foto = FileConverterService.ConvertToBase64(file.OpenReadStream());
        _context.Edit(libro);
        return RedirectToAction("Index");
    }

    public IActionResult Delete(Guid id)
    {
        _context.Delete(id);
        return RedirectToAction("Index");
    }
}
