using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthZ_Testing_Platform.Controllers
{
    public class AccessController : Controller
    {
        public IActionResult Public()
        {
            ViewData["Message"] = "Bienvenue, ceci est une page publique (Anonyme autorisé).";
            return View();
        }

        [Authorize]
        public IActionResult AuthenticatedOnly()
        {
            ViewData["Message"] = $"Bonjour {User.Identity?.Name}, vous êtes connecté.";
            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnly()
        {
            ViewData["Message"] = "ACCÈS ADMIN RÉUSSI !";
            return View();
        }

        [Authorize(Policy = "SeniorityCheck")] 
        public IActionResult PolicySecured()
        {
            ViewData["Message"] = "ACCÈS RÉSERVÉ : Vous avez le Claim d'ancienneté requis.";
            return View();
        }
    }
}

