using SmartFAQ.BLL.Services;
using SmartFAQ.DAL;
using SmartFAQ.Services;

Console.WriteLine("=== TEST EF CORE ===");

using SmartFAQContext contexte =
    new SmartFAQContextFactory()
        .CreateDbContext(args);

FaqDAL faqDal =
    new FaqDAL(contexte);

ConversationDAL conversationDal =
    new ConversationDAL(contexte);

NlpClientSimule nlp =
    new();

ChatbotService chatbot =
    new(
        faqDal,
        conversationDal,
        nlp,
        0.15);

var reponse =
    await chatbot.RepondreAsync(
        Guid.NewGuid(),
        "A quelle heure ouvrez-vous ?");

Console.WriteLine(
    reponse.Reponse);

Console.WriteLine(
    reponse.Source);

Console.ReadKey();