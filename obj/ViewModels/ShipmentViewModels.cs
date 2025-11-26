using System.ComponentModel.DataAnnotations;

namespace Alruswa.WebApp.ViewModels
{
    public class ShipmentViewModel
    {
        public int ShipmentId { get; set; }
        public string MasterBillNo { get; set; } = string.Empty;
        public SupplierViewModel? Supplier { get; set; }
        public PortViewModel? LoadingPort { get; set; }
        public PortViewModel? ArrivalPort { get; set; }
        public VesselViewModel? Vessel { get; set; }
        public CustomerViewModel? Customer { get; set; }
    }

    public class ShipmentCreateViewModel
    {
        public ShipmentViewModel Shipment { get; set; } = new ShipmentViewModel();
        public List<SelectListItem> Suppliers { get; set; } = new();
        public List<SelectListItem> Ports { get; set; } = new();
        public List<SelectListItem> Vessels { get; set; } = new();
        public List<SelectListItem> Agents { get; set; } = new();
        public List<SelectListItem> Lines { get; set; } = new();
        public List<SelectListItem> Customers { get; set; } = new();
    }

    public class SelectListItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class SupplierViewModel
    {
        public int SupplierId { get; set; }
        public string SupplierNameEn { get; set; } = string.Empty;
    }

    public class PortViewModel
    {
        public int PortId { get; set; }
        public string PortNameEn { get; set; } = string.Empty;
    }

    public class VesselViewModel
    {
        public int VesselId { get; set; }
        public string VesselNameEn { get; set; } = string.Empty;
    }

    public class CustomerViewModel
    {
        public int CustomerId { get; set; }
        public string CustomerNameEn { get; set; } = string.Empty;
    }

    public class AgentViewModel
    {
        public int AgentId { get; set; }
        public string AgentNameEn { get; set; } = string.Empty;
    }

    public class LineViewModel
    {
        public int LineId { get; set; }
        public string LineNameEn { get; set; } = string.Empty;
    }
}