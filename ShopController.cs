using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyHieuThuoc.Models.Data;
using System.Linq;

namespace QuanLyHieuThuoc.Controllers
{
    public class ShopController : Controller
    {
        private readonly MyDbContext _context;

        public ShopController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Shop/Index
        public async Task<IActionResult> Index()
        {
            // Lấy tất cả thuốc CHƯA BỊ XÓA (IsDeleted == false)
            // và nạp luôn thông tin LoaiThuoc (Eager Loading)
            var availableThuocs = await _context.Thuocs
                .Include(t => t.LoaiThuoc)
                .Where(t => t.IsDeleted == false)
                .ToListAsync();

            return View(availableThuocs);
        }
    }
}