using SmartFAQ.BLL.Services;
using SmartFAQ.DAL;
using SmartFAQ.Models.Models;
using SmartFAQ.Services;

Console.WriteLine("=== TEST EF CORE ===");
Console.WriteLine();

using SmartFAQContext contexte =
    new SmartFAQContextFactory()
        .CreateDbContext(args);

FaqDAL faqDal =
    new(contexte);

ConversationDAL conversationDal =
    new(contexte);

AdminDAL adminDal =
    new(contexte);

NlpClientSimule nlp =
    new();

ChatbotService chatbot =
    new(
        faqDal,
        conversationDal,
        nlp,
        0.15);

AdminService adminService =
    new(adminDal);

//
// TEST CHATBOT
//

Console.WriteLine("=== TEST CHATBOT ===");

var reponse =
    await chatbot.RepondreAsync(
        Guid.NewGuid(),
        "A quelle heure ouvrez-vous ?");

Console.WriteLine(
    $"Réponse : {reponse.Reponse}");

Console.WriteLine(
    $"Source : {reponse.Source}");

Console.WriteLine();

//
// TEST ADMINISTRATEUR
//

Console.WriteLine(
    "=== TEST ADMIN SERVICE ===");

if (adminDal.ObtenirParNomUtilisateur(
        "superadmin") == null)
{
    adminService.CreerAdministrateur(
        "superadmin",
        "Admin123!");

    Console.WriteLine(
        "Administrateur créé.");
}

Admin? adminValide =
    adminService.Authentifier(
        "superadmin",
        "Admin123!");

Console.WriteLine(
    adminValide != null
        ? "Connexion réussie"
        : "Connexion refusée");

Admin? adminInvalide =
    adminService.Authentifier(
        "superadmin",
        "MauvaisMotDePasse");

Console.WriteLine(
    adminInvalide != null
        ? "Connexion réussie"
        : "Connexion refusée");

Console.WriteLine();

//
// TEST ADMIN DAL
//

Console.WriteLine(
    "=== TEST LISTE ADMINS ===");

var admins =
    adminDal.ObtenirTous();

Console.WriteLine(
    $"Nombre admins : {admins.Count}");

foreach (Admin admin in admins)
{
    Console.WriteLine(
        admin.NomUtilisateur);
}

Console.WriteLine();

//
// TEST PBKDF2
//

Console.WriteLine(
    "=== TEST MOT DE PASSE ===");

var resultatHash =
    MotDePasse.Hacher(
        "Admin123!");

Console.WriteLine(
    $"Hash : {Convert.ToBase64String(resultatHash.hash)}");

Console.WriteLine(
    $"Sel  : {Convert.ToBase64String(resultatHash.sel)}");

bool valide =
    MotDePasse.Verifier(
        "Admin123!",
        resultatHash.hash,
        resultatHash.sel);

Console.WriteLine(
    $"Mot de passe valide   : {valide}");

bool invalide =
    MotDePasse.Verifier(
        "MauvaisMotDePasse",
        resultatHash.hash,
        resultatHash.sel);

Console.WriteLine(
    $"Mot de passe invalide : {invalide}");

Console.WriteLine();
Console.WriteLine("=== FIN DES TESTS ===");

Console.ReadKey();