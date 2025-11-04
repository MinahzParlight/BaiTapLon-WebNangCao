using Microsoft.EntityFrameworkCore;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Models;

namespace QuanLiCafeSaaS.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;
        public int BusinessID { get; set; }

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy danh sách khách hàng (đọc-only, không cần tracking)
        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customers
                .Where(c => c.BusinessID == BusinessID)
                .ToListAsync();
        }

        // Lấy 1 khách hàng để chỉnh sửa (cần tracking)
        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerID == id && c.BusinessID == BusinessID);
        }

        public async Task AddAsync(Customer customer)
        {
            customer.BusinessID = BusinessID;
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
            var existing = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerID == customer.CustomerID && c.BusinessID == BusinessID);

            if (existing == null )
                throw new UnauthorizedAccessException("Không có quyền chỉnh sửa sản phẩm này.");

            _context.Entry(existing).CurrentValues.SetValues(customer);
            _context.Entry(existing).Property(c => c.BusinessID).IsModified = false;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
           var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerID == id && c.BusinessID == BusinessID);

            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new UnauthorizedAccessException("Không có quyền xóa khách hàng này.");
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return _context.Customers.Any(e => e.CustomerID == id && e.BusinessID == BusinessID);
        }
    }
}
