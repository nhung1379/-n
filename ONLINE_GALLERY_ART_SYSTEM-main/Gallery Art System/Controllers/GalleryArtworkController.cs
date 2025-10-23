using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gallery_Art_System.Models;

namespace Gallery_Art_System.Controllers
{
    public class GalleryArtworkController : Controller
    {
        private readonly ONLINE_GALLERY_ART_SYSTEMContext ctx;

        public GalleryArtworkController(ONLINE_GALLERY_ART_SYSTEMContext context)
        {
            ctx = context;
        }

        // ========== INDEX ==========
        public IActionResult Index()
        {
            var list = ctx.GalleryArtworks
                          .Include(g => g.Gallery)
                          .Include(a => a.Artwork)
                          .OrderByDescending(x => x.AddedAt)
                          .ToList();
            return View(list); // View này sẽ là Views/GalleryArtwork/Index.cshtml
        }

        // ========== CREATE ==========
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Galleries = ctx.Galleries.ToList();
            ViewBag.Artworks = ctx.Artworks.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GalleryArtwork model)
        {
            if (ModelState.IsValid)
            {
                model.AddedAt = DateTime.Now;
                ctx.GalleryArtworks.Add(model);
                ctx.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Galleries = ctx.Galleries.ToList();
            ViewBag.Artworks = ctx.Artworks.ToList();
            return View(model);
        }

        // ========== EDIT ==========
        [HttpGet]
        public IActionResult Edit(int galleryId, int artworkId)
        {
            var item = ctx.GalleryArtworks
                          .FirstOrDefault(x => x.GalleryId == galleryId && x.ArtworkId == artworkId);
            if (item == null) return NotFound();

            ViewBag.Galleries = ctx.Galleries.ToList();
            ViewBag.Artworks = ctx.Artworks.ToList();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(GalleryArtwork model)
        {
            if (ModelState.IsValid)
            {
                ctx.GalleryArtworks.Update(model);
                ctx.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Galleries = ctx.Galleries.ToList();
            ViewBag.Artworks = ctx.Artworks.ToList();
            return View(model);
        }

        // ========== DELETE ==========
        public IActionResult Delete(int galleryId, int artworkId)
        {
            var item = ctx.GalleryArtworks
                          .FirstOrDefault(x => x.GalleryId == galleryId && x.ArtworkId == artworkId);
            if (item != null)
            {
                ctx.GalleryArtworks.Remove(item);
                ctx.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
