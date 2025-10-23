using Gallery_Art_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using X.PagedList.Extensions;

namespace Gallery_Art_System.Controllers
{
    public class GalleryController : Controller
    {
        private readonly ONLINE_GALLERY_ART_SYSTEMContext _context;

        public GalleryController(ONLINE_GALLERY_ART_SYSTEMContext context)
        {
            _context = context;
        }

        // ========== INDEX ==========
        public IActionResult Index(int? pageNumber)
        {
            int pageSize = 5;
            int pageIndex = pageNumber ?? 1;

            var galleries = _context.Galleries
                .Include(g => g.User)
                .OrderByDescending(g => g.GalleryId)
                .ToPagedList(pageIndex, pageSize);

            return View(galleries);
        }

        // ========== DETAILS ==========
        public async Task<IActionResult> Details(int id)
        {
            var gallery = await _context.Galleries
                .Include(g => g.User)
                .FirstOrDefaultAsync(g => g.GalleryId == id);

            if (gallery == null)
                return NotFound();

            return View(gallery);
        }

        // ========== CREATE ==========
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Users = _context.Users.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Gallery gallery)
        {
            if (ModelState.IsValid)
            {
                gallery.CreatedAt = DateTime.Now;
                _context.Add(gallery);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Users = _context.Users.ToList();
            return View(gallery);
        }

        // ========== EDIT ==========
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var gallery = await _context.Galleries.FindAsync(id);
            if (gallery == null)
                return NotFound();

            ViewBag.Users = _context.Users.ToList();
            return View(gallery);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Gallery gallery)
        {
            if (ModelState.IsValid)
            {
                _context.Update(gallery);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Users = _context.Users.ToList();
            return View(gallery);
        }

        // ========== DELETE ==========
        public IActionResult Delete(int id)
        {
            var gallery = _context.Galleries.Find(id);
            if (gallery != null)
            {
                _context.Galleries.Remove(gallery);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
