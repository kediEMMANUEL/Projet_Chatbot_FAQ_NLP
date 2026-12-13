using SmartFAQ.BLL.Services;
using SmartFAQ.DAL;
using SmartFAQ.Models;
using SmartFAQ.Models.Models;
using SmartFAQ.Services;

Console.WriteLine("=== TEST EF CORE ===");
Console.WriteLine();

using SmartFAQContext contexte =
    new SmartFAQContextFactory()
        .CreateDbContext(args);


if (!contexte.Faqs.Any())
{
    contexte.Faqs.AddRange(
        new EntreeFaq
        {
            Question =
                "Quelles sont vos heures d'ouverture ?",

            Reponse =
                "Nous sommes ouverts de 9h à 17h.",

            MotsCles =
                "heure heures horaire ouverture ouvre ouvrez ouvert fermeture",

            Categorie =
                "Général",

            Actif = true
        },

        new EntreeFaq
        {
            Question =
                "Comment puis-je réinitialiser mon mot de passe ?",

            Reponse =
                "Cliquez sur Mot de passe oublié à la page de connexion.",

            MotsCles =
                "mot passe password compte connexion accès réinitialiser oublier",

            Categorie =
                "Compte",

            Actif = true
        },

        new EntreeFaq
        {
            Question =
                "Quels modes de paiement acceptez-vous ?",

            Reponse =
                "Nous acceptons Visa, Mastercard et les virements bancaires.",

            MotsCles =
                "paiement payer visa mastercard carte crédit facture virement",

            Categorie =
                "Paiement",

            Actif = true
        });

    contexte.SaveChanges();

    Console.WriteLine(
        "FAQ de démonstration ajoutées.");
}
 

FaqDAL faqDal = new(contexte);

Console.WriteLine("=== TEST FAQ ===");

foreach (var faq in faqDal.ObtenirToutes())
{
    Console.WriteLine(
        $"{faq.IdFaq} - {faq.Question}");
}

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
Console.WriteLine("=== TEST MOT DE PASSE FAQ ===");

var reponseMdp =
    await chatbot.RepondreAsync(
        Guid.NewGuid(),
        "J'ai oublié mon mot de passe");

Console.WriteLine(
    $"Réponse : {reponseMdp.Reponse}");

Console.WriteLine(
    $"Source : {reponseMdp.Source}");

Console.WriteLine();

Console.WriteLine("=== TEST PAIEMENT FAQ ===");

var reponsePaiement =
    await chatbot.RepondreAsync(
        Guid.NewGuid(),
        "Puis-je payer avec Visa ?");

Console.WriteLine(
    $"Réponse : {reponsePaiement.Reponse}");

Console.WriteLine(
    $"Source : {reponsePaiement.Source}");

Console.WriteLine();

//
// TEST ADMINISTRATEUR
//

Console.WriteLine("=== TEST ADMIN SERVICE ===");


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

Console.WriteLine("=== TEST LISTE ADMINS ===");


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

Console.WriteLine("=== TEST MOT DE PASSE ===");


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

Console.WriteLine($"Mot de passe invalide : {invalide}");


Console.WriteLine();
Console.WriteLine("=== FIN DES TESTS ===");

Console.ReadKey();