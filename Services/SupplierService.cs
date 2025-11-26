using Microsoft.EntityFrameworkCore;
using Alruswa.WebApp.Data;
using Alruswa.WebApp.Models;

namespace Alruswa.WebApp.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly AppDbContext _context;

        public SupplierService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Supplier>> GetAllSuppliersAsync()
        {
            return await _context.Suppliers
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Supplier?> GetSupplierByIdAsync(int id)
        {
            return await _context.Suppliers.FindAsync(id);
        }

        public async Task<Supplier> CreateSupplierAsync(Supplier supplier)
        {
            // التحقق من عدم تكرار الاسم الإنجليزي
            var existingSupplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.NameEn == supplier.NameEn);

            if (existingSupplier != null)
            {
                throw new InvalidOperationException("الاسم الإنجليزي للعميل موجود مسبقاً");
            }

            supplier.CreatedAt = DateTime.UtcNow;
            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
            return supplier;
        }

        public async Task<Supplier?> UpdateSupplierAsync(int id, Supplier supplier)
        {
            var existingSupplier = await _context.Suppliers.FindAsync(id);
            if (existingSupplier == null)
                return null;

            // التحقق من عدم تكرار الاسم الإنجليزي (استثناء العميل الحالي)
            var duplicateSupplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.NameEn == supplier.NameEn && s.Id != id);

            if (duplicateSupplier != null)
            {
                throw new InvalidOperationException("الاسم الإنجليزي للعميل موجود مسبقاً");
            }

            existingSupplier.Name = supplier.Name;
            existingSupplier.NameEn = supplier.NameEn;
            existingSupplier.Phone = supplier.Phone;
            existingSupplier.Email = supplier.Email;
            existingSupplier.Address = supplier.Address;
            existingSupplier.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingSupplier;
        }

        public async Task<bool> DeleteSupplierAsync(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null)
                return false;

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
            return true;
        }

        // دالة بحث إضافية
        public async Task<List<Supplier>> SearchSuppliersAsync(string searchTerm)
        {
            return await _context.Suppliers
                .Where(s => s.Name.Contains(searchTerm) || 
                           s.NameEn.Contains(searchTerm) ||
                           s.Phone.Contains(searchTerm) ||
                           s.Email.Contains(searchTerm))
                .OrderBy(s => s.Name)
                .ToListAsync();
        }
    }
}