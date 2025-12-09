using System;
using System.Threading.Tasks;
using BanqueGestion.Web.Models.ViewModels;
using BanqueGestion.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BanqueGestion.Web.Controllers
{
    public class CompteController : Controller
    {
        private readonly ICompteService _compteService;

        public CompteController(ICompteService compteService)
        {
            _compteService = compteService;
        }

        
        public IActionResult Recherche()
        {
            return View();
        }

        
        [HttpPost]
        public IActionResult Recherche(string numeroCompte)
        {
            if (string.IsNullOrEmpty(numeroCompte))
            {
                ModelState.AddModelError("", "Veuillez saisir un numéro de compte.");
                return View();
            }

            return RedirectToAction("Details", new { numeroCompte });
        }

        
        public async Task<IActionResult> Details(string numeroCompte, string? filtreType, int page = 1)
        {
            try
            {
                var viewModel = await _compteService.GetCompteDetailsAsync(numeroCompte, filtreType, page);
                return View(viewModel);
            }
            catch (ArgumentException)
            {
                TempData["ErrorMessage"] = $"Compte {numeroCompte} non trouvé.";
                return RedirectToAction("Recherche");
            }
        }
    }
}