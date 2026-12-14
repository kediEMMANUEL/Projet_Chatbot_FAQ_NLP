using Microsoft.AspNetCore.Mvc;
using SmartFAQ.BLL.Services;
using SmartFAQ.DAL;
using SmartFAQ.Web.Models;

namespace SmartFAQ.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly SmartFAQContext _context;

        public AccountController(
            SmartFAQContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(
                new LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(
            LoginViewModel model)
        {
            AdminDAL adminDal =
                new(_context);

            AdminService adminService =
                new(adminDal);

            var admin =
                adminService.Authentifier(
                    model.NomUtilisateur,
                    model.MotPasse);

            if (admin != null)
            {
                HttpContext.Session
                    .SetString(
                        "Admin",
                        admin.NomUtilisateur);

                return RedirectToAction(
                    "Index",
                    "Admin");
            }

            model.MessageErreur =
                "Nom d'utilisateur ou mot de passe invalide.";

            return View(model);
        }
    }
}
