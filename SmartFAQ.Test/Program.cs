using SmartFAQ.BLL;
using SmartFAQ.Models;

FaqMatcher matcher = new();

double score =
    FaqMatcher.Similarite(
        "A quelle heure ouvrez-vous ?",
        "Quelles sont vos heures d'ouverture ?");

Console.WriteLine($"Score = {score}");

List<EntreeFaq> faqs = new()
{
    new EntreeFaq
    {
        IdFaq = 1,
        Question = "Quelles sont vos heures d'ouverture ?",
        MotsCles = "horaire ouvert fermé",
        Reponse = "Nous sommes ouverts de 9h à 17h.",
        Actif = true
    }
};

var resultat =
    matcher.MeilleureReponse(
        "A quelle heure ouvrez-vous ?",
        faqs);

Console.WriteLine(
    $"Score : {resultat.score}");

Console.WriteLine(
    $"Question : {resultat.entree?.Question}");

Console.ReadKey();