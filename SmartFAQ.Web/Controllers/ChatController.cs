using Microsoft.AspNetCore.Mvc;
using SmartFAQ.BLL.Services;
using SmartFAQ.DAL;
using SmartFAQ.Services;
using SmartFAQ.Web.Models;

namespace SmartFAQ.Web.Controllers;

public class ChatController : Controller
{
    private readonly SmartFAQContext _context;

    public ChatController(SmartFAQContext context)

    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new ChatViewModel());
        
    }

    [HttpPost]
    public async Task<IActionResult> Index(ChatViewModel model)

    {
        FaqDAL faqDal = new(_context);


        ConversationDAL conversationDal = new(_context);


        NlpClientSimule nlp = new();


        ChatbotService chatbot =
            new(
                faqDal,
                conversationDal,
                nlp,
                0.15);

        var reponse =
            await chatbot.RepondreAsync(
                Guid.NewGuid(),
                model.Question);

        model.Reponse = reponse.Reponse;


        model.Source = reponse.Source.ToString();



        var historique = HttpContext.Session.GetString("Historique") ?? "";

     

        historique += $"Vous : {model.Question}\n";


        historique += $"Bot : {reponse.Reponse}\n\n";


        HttpContext.Session.SetString("Historique", historique);
        

        model.Historique = historique

            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
               
            .ToList();


        return View(model);
    }

    
}
