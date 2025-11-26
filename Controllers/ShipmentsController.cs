using Microsoft.AspNetCore.Mvc;
using Alruswa.WebApp.Models;
using Alruswa.WebApp.Services;
using Alruswa.WebApp.ViewModels;

namespace Alruswa.WebApp.Controllers
{
    public class ShipmentsController : Controller
    {
        private readonly IShipmentService _shipmentService;

        public ShipmentsController(IShipmentService shipmentService)
        {
            _shipmentService = shipmentService;
        }

        // GET: Shipments
        public async Task<IActionResult> Index()
        {
            var shipments = await _shipmentService.GetAllShipmentsAsync();
            return View(shipments);
        }

        // GET: Shipments/Create
        public async Task<IActionResult> Create()
        {
            var viewModel = await _shipmentService.GetCreateDataAsync();
            return View(viewModel);
        }

        // POST: Shipments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Shipment shipment)
        {
            if (ModelState.IsValid)
            {
                await _shipmentService.CreateShipmentAsync(shipment);
                return RedirectToAction(nameof(Index));
            }

            var viewModel = await _shipmentService.GetCreateDataAsync();
            return View(viewModel);
        }

        // GET: Shipments/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var shipment = await _shipmentService.GetShipmentByIdAsync(id);
            if (shipment == null)
            {
                return NotFound();
            }

            var viewModel = await _shipmentService.GetCreateDataAsync();
            ViewBag.Shipment = shipment;
            return View(viewModel);
        }

        // POST: Shipments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Shipment shipment)
        {
            if (id != shipment.ShipmentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var updatedShipment = await _shipmentService.UpdateShipmentAsync(id, shipment);
                if (updatedShipment == null)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }

            var viewModel = await _shipmentService.GetCreateDataAsync();
            ViewBag.Shipment = shipment;
            return View(viewModel);
        }

        // GET: Shipments/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var shipment = await _shipmentService.GetShipmentByIdAsync(id);
            if (shipment == null)
            {
                return NotFound();
            }
            return View(shipment);
        }

        // POST: Shipments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _shipmentService.DeleteShipmentAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}