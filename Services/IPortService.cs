using Alruswa.WebApp.Models;

namespace Alruswa.WebApp.Services
{
    public interface IPortService
    {
        Task<List<Port>> GetAllPortsAsync();
        Task<Port?> GetPortByIdAsync(int id);
        Task<Port> CreatePortAsync(Port port);
        Task<Port?> UpdatePortAsync(int id, Port port);
        Task<bool> DeletePortAsync(int id);
    }
}