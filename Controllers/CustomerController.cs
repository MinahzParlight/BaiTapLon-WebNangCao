using Microsoft.AspNetCore.Mvc;
using QuanLiCafeSaaS.Controllers.Base;
using QuanLiCafeSaaS.Models;
using QuanLiCafeSaaS.Repositories;
using QuanLiCafeSaaS.Data;

namespace QuanLiCafeSaaS.Controllers
{
    public class CustomerController : AppControllerBase
    {
        private readonly ICustomerRepository _customerRepo;

        public CustomerController(ICustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }

        public async Task<IActionResult> Index()
        {
            
            return await RequireLoginAsync(async () =>
            {
                _customerRepo.BusinessID = BusinessID;
            var customer = await _customerRepo.GetAllAsync();
                return View(customer);
            });
        }

        public async Task<IActionResult> Details(int id)
        {
            return await RequireLoginAsync(async () =>
            {
                _customerRepo.BusinessID = BusinessID;
                var customer = await _customerRepo.GetByIdAsync(id);
                if (customer == null) return NotFound();
                return View(customer);
            });
        }

        public IActionResult Create()
        {
            return RequireLogin(() => View());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            return await RequireLoginAsync(async () =>
            {
                if (!ModelState.IsValid)
                    return View(customer);
                _customerRepo.BusinessID = BusinessID;
                await _customerRepo.AddAsync(customer);

                TempData["SuccessMessage"] = "Thêm khách hàng thành công!";
                return RedirectToAction(nameof(Index));
            });
        }

        public async Task<IActionResult> Edit(int id)
        {
            return await RequireLoginAsync(async () =>
            {
                _customerRepo.BusinessID = BusinessID;
                var customer = await _customerRepo.GetByIdAsync(id);
                if (customer == null) return NotFound();
                return View(customer);
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.CustomerID) return NotFound();
            return await RequireLoginAsync(async () =>
            {
                _customerRepo.BusinessID = BusinessID;
                if (!ModelState.IsValid) return View(customer);

                await _customerRepo.UpdateAsync(customer);

                TempData["SuccessMessage"] = "Cập nhật khách hàng thành công!";
                return RedirectToAction(nameof(Index));
            });
        }

        public async Task<IActionResult> Delete(int id)
        {
            return await RequireLoginAsync(async () =>
            {
                _customerRepo.BusinessID = BusinessID;
                var customer = await _customerRepo.GetByIdAsync(id);
                if (customer == null) return NotFound();
                return View(customer);
            });
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            return await RequireLoginAsync(async () =>
            {
                _customerRepo.BusinessID = BusinessID;
                await _customerRepo.DeleteAsync(id);

                TempData["SuccessMessage"] = "Xóa khách hàng thành công!";
                return RedirectToAction(nameof(Index));
            });
        }
    }
}
