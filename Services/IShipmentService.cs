using Alruswa.WebApp.Models;
using Alruswa.WebApp.ViewModels;

namespace Alruswa.WebApp.Services
{
    public interface IShipmentService
    {
        Task<List<ShipmentViewModel>> GetAllShipmentsAsync();
        Task<Shipment?> GetShipmentByIdAsync(int id);
        Task<Shipment> CreateShipmentAsync(Shipment shipment);
        Task<Shipment?> UpdateShipmentAsync(int id, Shipment shipment);
        Task<bool> DeleteShipmentAsync(int id);
        Task<ShipmentCreateViewModel> GetCreateDataAsync();
    }
}