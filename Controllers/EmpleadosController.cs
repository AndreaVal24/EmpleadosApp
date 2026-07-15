using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmpleadosApp.Data;
using EmpleadosApp.Models;

namespace EmpleadosApp.Controllers
{
    public class EmpleadosController : Controller
    {
        private readonly AppDbContext _context;

        // ASP.NET nos entrega el contexto aquí (inyección de dependencias)
        public EmpleadosController(AppDbContext context)
        {
            _context = context;
        }

        // READ: lista todos los empleados
        public async Task<IActionResult> Index()
        {
            var lista = await _context.Empleados.ToListAsync();
            return View(lista);
        }

        // CREATE (GET): muestra el formulario vacío
        public IActionResult Create()
        {
            return View();
        }

        // CREATE (POST): recibe y guarda el empleado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Empleado empleado)
        {
            if (!ModelState.IsValid)
                return View(empleado);

            _context.Add(empleado);
            await _context.SaveChangesAsync();   // sin esto NO se guarda
            return RedirectToAction("Index");
        }

        // UPDATE (GET): busca el empleado y muestra el formulario lleno
        public async Task<IActionResult> Edit(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null) return NotFound();
            return View(empleado);
        }

        // UPDATE (POST): guarda los cambios
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Empleado empleado)
        {
            if (!ModelState.IsValid)
                return View(empleado);

            _context.Update(empleado);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // DELETE (GET): muestra la confirmación
        public async Task<IActionResult> Delete(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null) return NotFound();
            return View(empleado);
        }

        // DELETE (POST): elimina de verdad
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado != null)
            {
                _context.Empleados.Remove(empleado);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
