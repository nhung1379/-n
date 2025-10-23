using Gallery_Art_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList.Extensions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace Gallery_Art_System.Controllers
{
    public class ExhibitionController : Controller
    {
        private readonly ONLINE_GALLERY_ART_SYSTEMContext _context;
        private readonly IWebHostEnvironment _env;

        public ExhibitionController(ONLINE_GALLERY_ART_SYSTEMContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Exhibition
        public IActionResult Index(int? pageNumber)
        {
            int pageSize = 5;
            int pageIndex = pageNumber ?? 1;

            var exhibitions = _context.Exhibitions
                .OrderByDescending(e => e.ExhibitionId)
                .ToPagedList(pageIndex, pageSize);

            return View(exhibitions);
        }

        // GET: Exhibition/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Exhibition/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Exhibition exhibition, IFormFile ImageFile)
        {
            if (ModelState.IsValid)
            {
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    // Tạo thư mục nếu chưa có
                    string uploadFolder = Path.Combine(_env.WebRootPath, "images", "exhibitions");
                    Directory.CreateDirectory(uploadFolder);

                    // Đặt tên file duy nhất
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                    string filePath = Path.Combine(uploadFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    exhibition.ImageUrl = "/images/exhibitions/" + fileName;
                }

                _context.Add(exhibition);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(exhibition);
        }

        // GET: Exhibition/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var exhibition = await _context.Exhibitions.FindAsync(id);
            if (exhibition == null)
                return NotFound();

            return View(exhibition);
        }

        // POST: Exhibition/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Exhibition exhibition, IFormFile? ImageFile)
        {
            if (id != exhibition.ExhibitionId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (ImageFile != null && ImageFile.Length > 0)
                    {
                        string uploadFolder = Path.Combine(_env.WebRootPath, "images", "exhibitions");
                        Directory.CreateDirectory(uploadFolder);

                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                        string filePath = Path.Combine(uploadFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await ImageFile.CopyToAsync(stream);
                        }

                        exhibition.ImageUrl = "/images/exhibitions/" + fileName;
                    }

                    _context.Update(exhibition);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExhibitionExists(exhibition.ExhibitionId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(exhibition);
        }

       
        public IActionResult Delete(int id)
        {
            var exhibition = _context.Exhibitions.Find(id);
            if (exhibition != null)
            {
                _context.Exhibitions.Remove(exhibition);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ExhibitionExists(int id)
        {
            return _context.Exhibitions.Any(e => e.ExhibitionId == id);
        }
    }
}
