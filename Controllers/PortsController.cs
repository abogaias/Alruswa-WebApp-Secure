using Microsoft.AspNetCore.Mvc;
using Alruswa.WebApp.Models;
using Alruswa.WebApp.Services;

namespace Alruswa.WebApp.Controllers
{
    public class PortsController : Controller
    {
        private readonly IPortService _portService;

        public PortsController(IPortService portService)
        {
            _portService = portService;
        }

        public async Task<IActionResult> Index()
        {
            var ports = await _portService.GetAllPortsAsync();
            return View(ports);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Port port)
        {
            if (ModelState.IsValid)
            {
                await _portService.CreatePortAsync(port);
                return RedirectToAction(nameof(Index));
            }
            return View(port);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var port = await _portService.GetPortByIdAsync(id);
            if (port == null)
            {
                return NotFound();
            }
            return View(port);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Port port)
        {
            if (id != port.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var updatedPort = await _portService.UpdatePortAsync(id, port);
                if (updatedPort == null)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(port);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var port = await _portService.GetPortByIdAsync(id);
            if (port == null)
            {
                return NotFound();
            }
            return View(port);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _portService.DeletePortAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}