using Microsoft.EntityFrameworkCore;
using Alruswa.WebApp.Data;
using Alruswa.WebApp.Models;

namespace Alruswa.WebApp.Services
{
    public class PortService : IPortService
    {
        private readonly AppDbContext _context;

        public PortService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Port>> GetAllPortsAsync()
        {
            return await _context.Ports
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Port?> GetPortByIdAsync(int id)
        {
            return await _context.Ports.FindAsync(id);
        }

        public async Task<Port> CreatePortAsync(Port port)
        {
            _context.Ports.Add(port);
            await _context.SaveChangesAsync();
            return port;
        }

        public async Task<Port?> UpdatePortAsync(int id, Port port) // ✅ fixed name
        {
            var existingPort = await _context.Ports.FindAsync(id);
            if (existingPort == null)
                return null;

            var duplicatePort = await _context.Ports
                .FirstOrDefaultAsync(p => p.NameEn == port.NameEn && p.Id != id);

            if (duplicatePort != null)
            {
                throw new InvalidOperationException("الاسم الإنجليزي الميناء موجود مسبقاً");
            }

            existingPort.Name = port.Name;
            existingPort.NameEn = port.NameEn;
            existingPort.PortCode = port.PortCode;
            existingPort.Type = port.Type;
            existingPort.Country = port.Country;
            existingPort.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingPort;
        }

        public async Task<bool> DeletePortAsync(int id)
        {
            var port = await _context.Ports.FindAsync(id);
            if (port == null)
                return false;

            _context.Ports.Remove(port);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
