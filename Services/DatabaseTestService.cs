using Alruswa.WebApp.Data;

namespace Alruswa.WebApp.Services
{
    public class DatabaseTestService
    {
        private readonly AppDbContext _context;

        public DatabaseTestService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                return await _context.Database.CanConnectAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في الاتصال: {ex.Message}");
                return false;
            }
        }
    }
}