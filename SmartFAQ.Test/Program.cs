using SmartFAQ.BLL.Services;
using SmartFAQ.DAL;
using SmartFAQ.Models.Models;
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

AdminDAL adminDal =
    new AdminDAL(contexte);

if (!contexte.Admins.Any())
{
    Admin admin = new()
    {
        NomUtilisateur = "admin",
        MotDePasseHash = new byte[] { 1, 2, 3 },
        Sel = new byte[] { 4, 5, 6 }
    };

    adminDal.Ajouter(admin);

    Console.WriteLine(
        "Administrateur ajouté.");
}

var admins =
    adminDal.ObtenirTous();

Console.WriteLine(
    $"Nombre admins : {admins.Count}");

foreach (var admin in admins)
{
    Console.WriteLine(
        admin.NomUtilisateur);
}

var resultatHash =
    MotDePasse.Hacher(
        "Admin123!");

Console.WriteLine(
    $"Hash : {Convert.ToBase64String(resultatHash.hash)}");

Console.WriteLine(
    $"Sel : {Convert.ToBase64String(resultatHash.sel)}");

bool valide =
    MotDePasse.Verifier(
        "Admin123!",
        resultatHash.hash,
        resultatHash.sel);

Console.WriteLine(
    $"Mot de passe valide : {valide}");

bool invalide =
    MotDePasse.Verifier(
        "MauvaisMotDePasse",
        resultatHash.hash,
        resultatHash.sel);

Console.WriteLine(
    $"Mot de passe invalide : {invalide}");

Console.ReadKey();