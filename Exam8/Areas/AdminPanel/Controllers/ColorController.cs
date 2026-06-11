using Exam8.Data;
using Exam8.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Exam8.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class ColorController : Controller
    {
        private readonly AppDbContext _context;

        public ColorController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.colors.ToListAsync());
        }
        public async Task<IActionResult> Delete(int? id)
        {
            Color? color = await _context.colors.FirstOrDefaultAsync(x => x.Id == id);
            if (color == null)
            {
                return NotFound();
            }

            _context.colors.Remove(color);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
