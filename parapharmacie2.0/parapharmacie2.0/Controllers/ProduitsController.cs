using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using parapharmacie2._0.Models;

namespace parapharmacie2._0.Controllers
{
    public class ProduitsController : Controller
    {
        private readonly ParapharmacieDbContext _context;

        public ProduitsController(ParapharmacieDbContext context)
        {
            _context = context;
        }

        // ================= LISTE DES PRODUITS =================
        public IActionResult Index(string search)
        {
            var produits = _context.Produits.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                produits = produits.Where(p =>
                    p.Nom.ToLower().Contains(search.ToLower()));
            }

            return View(produits.ToList());
        }

        // ================= SEARCH AJAX =================
        [HttpGet]
        public IActionResult Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Json(new List<object>());

            var produits = _context.Produits
                .AsNoTracking()
                .Where(p => p.Nom.ToLower().Contains(term.ToLower()))
                .Select(p => new
                {
                    id = p.IdProduit,
                    nom = p.Nom,
                    prix = p.Prix,
                    image = string.IsNullOrEmpty(p.Image)
                        ? "/images/default.png"
                        : "/images/" + p.Image
                })
                .Take(10)
                .ToList();

            return Json(produits);
        }

        // ================= DETAILS =================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var produit = await _context.Produits
                .Include(p => p.IdFournisseurNavigation)
                .FirstOrDefaultAsync(p => p.IdProduit == id);

            if (produit == null) return NotFound();

            return View(produit);
        }

        // ================= CREATE =================
        public IActionResult Create()
        {
            ViewData["IdFournisseur"] =
                new SelectList(_context.Fournisseurs, "IdFournisseur", "Nom");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Produit produit)
        {
            if (!ModelState.IsValid) return View(produit);

            _context.Add(produit);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ================= EDIT =================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var produit = await _context.Produits.FindAsync(id);
            if (produit == null) return NotFound();

            ViewData["IdFournisseur"] =
                new SelectList(_context.Fournisseurs, "IdFournisseur", "Nom", produit.IdFournisseur);

            return View(produit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Produit produit)
        {
            if (id != produit.IdProduit) return NotFound();

            if (!ModelState.IsValid) return View(produit);

            _context.Update(produit);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ================= DELETE =================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var produit = await _context.Produits
                .FirstOrDefaultAsync(p => p.IdProduit == id);

            if (produit == null) return NotFound();

            return View(produit);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit != null)
            {
                _context.Produits.Remove(produit);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
