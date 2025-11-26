using Microsoft.EntityFrameworkCore;
using Alruswa.WebApp.Data;
using Alruswa.WebApp.Models;

namespace Alruswa.WebApp.Services
{
    public class ClientService : IClientService
    {
        private readonly AppDbContext _context;

        public ClientService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Client>> GetAllClientsAsync()
        {
            return await _context.Clients
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Client?> GetClientByIdAsync(int id)
        {
            return await _context.Clients.FindAsync(id);
        }

        public async Task<Client> CreateClientAsync(Client client)
        {
            // التحقق من عدم تكرار الاسم الإنجليزي
            var existingClient = await _context.Clients
                .FirstOrDefaultAsync(c => c.NameEn == client.NameEn);

            if (existingClient != null)
            {
                throw new InvalidOperationException("الاسم الإنجليزي للعميل موجود مسبقاً");
            }

            client.CreatedAt = DateTime.UtcNow;
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            return client;
        }

        public async Task<Client?> UpdateClientAsync(int id, Client client)
        {
            var existingClient = await _context.Clients.FindAsync(id);
            if (existingClient == null)
                return null;

            // التحقق من عدم تكرار الاسم الإنجليزي (استثناء العميل الحالي)
            var duplicateClient = await _context.Clients
                .FirstOrDefaultAsync(c => c.NameEn == client.NameEn && c.Id != id);

            if (duplicateClient != null)
            {
                throw new InvalidOperationException("الاسم الإنجليزي للعميل موجود مسبقاً");
            }

            existingClient.Name = client.Name;
            existingClient.NameEn = client.NameEn;
            existingClient.Type = client.Type;
            existingClient.Phone = client.Phone;
            existingClient.Email = client.Email;
            existingClient.Address = client.Address;
            existingClient.CreditLimit = client.CreditLimit;
            existingClient.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingClient;
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return false;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return true;
        }

        // دالة بحث إضافية
        public async Task<List<Client>> SearchClientsAsync(string searchTerm)
        {
            return await _context.Clients
                .Where(c => c.Name.Contains(searchTerm) || 
                           c.NameEn.Contains(searchTerm) ||
                           c.Phone.Contains(searchTerm) ||
                           c.Email.Contains(searchTerm))
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}