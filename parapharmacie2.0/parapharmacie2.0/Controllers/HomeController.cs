using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using parapharmacie2._0.Models;

namespace parapharmacie2._0.Controllers
{
    public class HomeController : Controller
    {
        private readonly ParapharmacieDbContext _context;

        public HomeController(ParapharmacieDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var produits = await _context.Produits.ToListAsync();
            return View(produits);
        }

        public async Task<IActionResult> Details(int id)
        {
            var produit = await _context.Produits.FirstOrDefaultAsync(p => p.IdProduit == id);
            if (produit == null) return NotFound();
            return View(produit);
        }

        public IActionResult AjouterAuPanier(int id)
        {
            var panier = HttpContext.Session.GetString("Panier");
            var ids = string.IsNullOrEmpty(panier)
                ? new List<int>()
                : panier.Split(',').Select(int.Parse).ToList();

            ids.Add(id);
            HttpContext.Session.SetString("Panier", string.Join(",", ids));

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Panier()
        {
            var panier = HttpContext.Session.GetString("Panier");
            var ids = string.IsNullOrEmpty(panier)
                ? new List<int>()
                : panier.Split(',').Select(int.Parse).ToList();

            var produits = await _context.Produits
                .Where(p => ids.Contains(p.IdProduit))
                .ToListAsync();

            return View(produits);
        }
    }
}
