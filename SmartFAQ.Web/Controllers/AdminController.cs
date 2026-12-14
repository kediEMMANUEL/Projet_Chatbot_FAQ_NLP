using Microsoft.AspNetCore.Mvc;
using SmartFAQ.BLL.Services;
using SmartFAQ.DAL;
using SmartFAQ.Models;
using SmartFAQ.Web.Models;
using System.Text;

namespace SmartFAQ.Web.Controllers;

public class AdminController : Controller
{
    private readonly SmartFAQContext _context;

    private bool AdministrateurConnecte()
    {
        return HttpContext.Session
            .GetString("Admin")
            != null;
    }
    public AdminController(SmartFAQContext context)

    {
        _context = context;
    }

    public IActionResult Index()
    {
        if (!AdministrateurConnecte())
        {
            return RedirectToAction(
                "Login",
                "Account");
        }

        FaqDAL faqDal = new(_context);


        var faqs = faqDal.ObtenirToutes();


        return View(faqs);
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();

        return RedirectToAction(
            "Login");
    }

    public IActionResult Utilisateurs()
    {
        AdminDAL adminDal = new(_context);
        

        var admins = adminDal.ObtenirTous();


        return View(admins);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new EntreeFaq());

    }

    [HttpPost]
    public IActionResult Create(EntreeFaq faq)

    {
        if (string.IsNullOrWhiteSpace(faq.Question) ||
            string.IsNullOrWhiteSpace(faq.Reponse))
        {
            ModelState.AddModelError("", "La question et la réponse sont obligatoires.");

            return View(faq);
        }
        FaqDAL faqDal = new(_context);


        faqDal.Ajouter(faq);

        return RedirectToAction(nameof(Index));

    }

    // ====== EDIT GET ======

    [HttpGet]
    public IActionResult Edit(int id)
    {
        FaqDAL faqDal = new(_context);


        var faq =
            faqDal.ObtenirToutes()
                  .FirstOrDefault(f => f.IdFaq == id);


        if (faq == null)
        {
            return NotFound();
        }

        return View(faq);
    }

    [HttpGet]
    public IActionResult CreerAdmin()
    {
        return View();
    }

    // ====== EDIT POST ======

    [HttpPost]
    public IActionResult Edit(EntreeFaq faq)

    {
        FaqDAL faqDal = new(_context);


        faqDal.Modifier(faq);

        return RedirectToAction(nameof(Index));

    }

    [HttpPost]
    public IActionResult CreerAdmin(
    string nomUtilisateur,
    string motPasse)
    {
        AdminDAL adminDal =
            new(_context);

        AdminService adminService =
            new(adminDal);

        adminService.CreerAdministrateur(
            nomUtilisateur,
            motPasse);

        return RedirectToAction(
            nameof(Utilisateurs));
    }

    [HttpGet]
    public IActionResult Desactiver(int id)
    {
        FaqDAL faqDal = new(_context);


        var faq =
            faqDal.ObtenirToutes()
                  .FirstOrDefault(f => f.IdFaq == id);


        if (faq == null)
        {
            return NotFound();
        }

        faq.Actif = false;

        faqDal.Modifier(faq);

        return RedirectToAction(nameof(Index));

    }

    [HttpGet]
    public IActionResult Supprimer(int id)
    {
        var faq =
            _context.Faqs
                .FirstOrDefault(
                    f => f.IdFaq == id);

        if (faq == null)
        {
            return NotFound();
        }

        _context.Faqs.Remove(faq);

        _context.SaveChanges();

        return RedirectToAction(
            nameof(Index));
    }

    public IActionResult Conversations()
    {
        ConversationDAL conversationDal = new(_context);

        var conversations = conversationDal.ObtenirToutes();

        return View(conversations);
    }

    public IActionResult Dashboard()
    {
        var modele =
            new DashboardViewModel
            {
                NombreFaqs = _context.Faqs.Count(),

                NombreFaqsActives = _context.Faqs.Count(f => f.Actif),

                NombreConversations = _context.ConversationLogs.Count(),

                NombreReponsesFaq = _context.ConversationLogs.Count(c => c.Source == "FAQ"),

                NombreReponsesNlp = _context.ConversationLogs.Count(c => c.Source == "NLP")

            };

        return View(modele);
    }

    // METHODE POUR EXPORTER L'HISTORIQUE DES CONVERSATIONS 

    public IActionResult ExporterConversations()
    {
        ConversationDAL conversationDal =
            new(_context);

        var conversations =
            conversationDal.ObtenirToutes();

        StringBuilder csv =
            new();

        csv.AppendLine(
            "Date;Question;Reponse;Source;Score");

        foreach (var c in conversations)
        {
            csv.AppendLine(
                $"{c.DateHeure};" +
                $"{c.QuestionUtilisateur};" +
                $"{c.Reponse};" +
                $"{c.Source};" +
                $"{c.Score}");
        }

        byte[] bytes =
            Encoding.UTF8.GetBytes(
                csv.ToString());

        return File(
            bytes,
            "text/csv",
            $"ConversationsSmartFAQ_{DateTime.Now:yyyyMMdd}.csv");
    }

    

}