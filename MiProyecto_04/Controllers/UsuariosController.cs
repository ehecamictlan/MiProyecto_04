using Microsoft.AspNetCore.Mvc;
using MiProyecto_04.Data;
using MiProyecto_04.Models;

namespace MiProyecto_04.Controllers;

public class UsuariosController : Controller
{
    private readonly UsuariosContext _context;

    public UsuariosController(IConfiguration config)
    {
        _context = new UsuariosContext(config.GetConnectionString("DefaultConnection")!);
    }

    public IActionResult Index() => View(_context.List());

    public IActionResult Details(Guid id) => View(_context.Details(id));

    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Im253e04usuario u)
    {
        u.Id = Guid.NewGuid();
        _context.Create(u);
        return RedirectToAction("Index");
    }

    public IActionResult Edit(Guid id) => View(_context.Details(id));

    [HttpPost]
    public IActionResult Edit(Im253e04usuario u)
    {
        _context.Edit(u);
        return RedirectToAction("Index");
    }

    public IActionResult Delete(Guid id)
    {
        _context.Delete(id);
        return RedirectToAction("Index");
    }
}
