using Microsoft.EntityFrameworkCore;
using Alruswa.WebApp.Data;
using Alruswa.WebApp.Models;
using Alruswa.WebApp.ViewModels;

namespace Alruswa.WebApp.Services
{
    public class ShipmentService : IShipmentService
    {
        private readonly AppDbContext _context;

        public ShipmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ShipmentViewModel>> GetAllShipmentsAsync()
        {
            return await _context.Shipments
                .Include(s => s.Supplier)
                .Include(s => s.LoadingPort)
                .Include(s => s.ArrivalPort)
                .Include(s => s.Vessel)
                .Include(s => s.Customer)
                .Select(s => new ShipmentViewModel
                {
                    ShipmentId = s.ShipmentId,
                    MasterBillNo = s.MasterBillNo,
                    Supplier = s.Supplier != null ? new SupplierViewModel 
                    { 
                        SupplierId = s.Supplier.SupplierId, 
                        SupplierNameEn = s.Supplier.SupplierNameEn 
                    } : null,
                    LoadingPort = s.LoadingPort != null ? new PortViewModel 
                    { 
                        PortId = s.LoadingPort.PortId, 
                        PortNameEn = s.LoadingPort.PortNameEn 
                    } : null,
                    ArrivalPort = s.ArrivalPort != null ? new PortViewModel 
                    { 
                        PortId = s.ArrivalPort.PortId, 
                        PortNameEn = s.ArrivalPort.PortNameEn 
                    } : null,
                    Vessel = s.Vessel != null ? new VesselViewModel 
                    { 
                        VesselId = s.Vessel.VesselId, 
                        VesselNameEn = s.Vessel.VesselNameEn 
                    } : null,
                    Customer = s.Customer != null ? new CustomerViewModel 
                    { 
                        CustomerId = s.Customer.CustomerId, 
                        CustomerNameEn = s.Customer.CustomerNameEn 
                    } : null
                })
                .ToListAsync();
        }

        public async Task<Shipment?> GetShipmentByIdAsync(int id)
        {
            return await _context.Shipments
                .Include(s => s.Supplier)
                .Include(s => s.LoadingPort)
                .Include(s => s.ArrivalPort)
                .Include(s => s.Vessel)
                .Include(s => s.Agent)
                .Include(s => s.Line)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.ShipmentId == id);
        }

        public async Task<Shipment> CreateShipmentAsync(Shipment shipment)
        {
            shipment.CreatedAt = DateTime.UtcNow;
            _context.Shipments.Add(shipment);
            await _context.SaveChangesAsync();
            return shipment;
        }

        public async Task<Shipment?> UpdateShipmentAsync(int id, Shipment shipment)
        {
            var existingShipment = await _context.Shipments.FindAsync(id);
            if (existingShipment == null)
                return null;

            existingShipment.SupplierId = shipment.SupplierId;
            existingShipment.LoadingPortId = shipment.LoadingPortId;
            existingShipment.TransitPortId = shipment.TransitPortId;
            existingShipment.ArrivalPortId = shipment.ArrivalPortId;
            existingShipment.VesselId = shipment.VesselId;
            existingShipment.AgentId = shipment.AgentId;
            existingShipment.LineId = shipment.LineId;
            existingShipment.CustomerId = shipment.CustomerId;
            existingShipment.ExpectedArrivalDate = shipment.ExpectedArrivalDate;
            existingShipment.MasterBillNo = shipment.MasterBillNo;
            existingShipment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingShipment;
        }

        public async Task<bool> DeleteShipmentAsync(int id)
        {
            var shipment = await _context.Shipments.FindAsync(id);
            if (shipment == null)
                return false;

            _context.Shipments.Remove(shipment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ShipmentCreateViewModel> GetCreateDataAsync()
        {
            return new ShipmentCreateViewModel
            {
                Suppliers = await _context.Suppliers
                    .Select(s => new SelectListItem { Id = s.SupplierId, Name = s.SupplierNameEn })
                    .ToListAsync(),
                Ports = await _context.Ports
                    .Select(p => new SelectListItem { Id = p.PortId, Name = p.PortNameEn })
                    .ToListAsync(),
                Vessels = await _context.Vessels
                    .Select(v => new SelectListItem { Id = v.VesselId, Name = v.VesselNameEn })
                    .ToListAsync(),
                Agents = await _context.Agents
                    .Select(a => new SelectListItem { Id = a.AgentId, Name = a.AgentNameEn })
                    .ToListAsync(),
                Lines = await _context.Lines
                    .Select(l => new SelectListItem { Id = l.LineId, Name = l.LineNameEn })
                    .ToListAsync(),
                Customers = await _context.Customers
                    .Select(c => new SelectListItem { Id = c.CustomerId, Name = c.CustomerNameEn })
                    .ToListAsync()
            };
        }
    }
}