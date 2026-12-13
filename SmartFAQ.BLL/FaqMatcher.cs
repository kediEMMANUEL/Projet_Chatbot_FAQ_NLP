using System.Globalization;
using System.Text;
using SmartFAQ.Models;

namespace SmartFAQ.BLL;

public class FaqMatcher
{
    private static readonly HashSet<string> MotsVides =
    [
        "le", "la", "les",
        "un", "une", "des",
        "de", "du",
        "et", "ou",
        "a", "à",
        "je", "tu", "il",
        "elle", "nous", "vous",
        "est", "sont",
        "que", "qui", "quoi",
        "quel", "quelle",
        "quels", "quelles",
        "comment",
        "pour",
        "en",
        "au",
        "aux",
        "mon",
        "ma",
        "mes",
        "ton",
        "ta",
        "tes",
        "notre",
        "votre",
        "vos"
    ];

    private static string NormaliserMot(
        string mot)
    {
        mot = mot.Trim();

        if (mot.EndsWith("s")
            && mot.Length > 3)
        {
            mot = mot[..^1];
        }

        return mot switch
        {
            "ouvre" => "ouvert",
            "ouvrez" => "ouvert",
            "ouvrir" => "ouvert",
            "ouverte" => "ouvert",
            "ouverture" => "ouvert",

            "heure" => "horaire",
            "heures" => "horaire",
            "horaires" => "horaire",

            "paiements" => "paiement",
            "payer" => "paiement",

            "mot" => "motdepasse",
            "password" => "motdepasse",

            _ => mot
        };
    }

    public static HashSet<string> ExtraireMots(
        string texte)
    {
        StringBuilder sb = new();

        foreach (char c in texte
                     .ToLowerInvariant()
                     .Normalize(
                        NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c)
                == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            sb.Append(
                char.IsLetterOrDigit(c)
                ? c
                : ' ');
        }

        return sb
            .ToString()
            .Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries)
            .Select(NormaliserMot)
            .Where(m =>
                m.Length > 1 &&
                !MotsVides.Contains(m))
            .ToHashSet();
    }

    public static double Similarite(
        string phrase1,
        string phrase2)
    {
        var mots1 =
            ExtraireMots(phrase1);

        var mots2 =
            ExtraireMots(phrase2);

        if (mots1.Count == 0 ||
            mots2.Count == 0)
        {
            return 0;
        }

        int communs =
            mots1.Intersect(mots2)
                 .Count();

        int total =
            mots1.Union(mots2)
                 .Count();

        return (double)communs / total;
    }

    public (
        EntreeFaq? entree,
        double score)
        MeilleureReponse(
            string question,
            IEnumerable<EntreeFaq> faqs)
    {
        EntreeFaq? meilleure =
            null;

        double meilleurScore =
            0;

        foreach (var faq in faqs
                     .Where(f => f.Actif))
        {
            double scoreQuestion =
                Similarite(
                    question,
                    faq.Question);

            double scoreMotsCles =
                Similarite(
                    question,
                    faq.MotsCles);

            double score =
                Math.Max(
                    scoreQuestion,
                    scoreMotsCles);

 

            if (score >
                meilleurScore)
            {
                meilleurScore =
                    score;

                meilleure =
                    faq;
            }
        }

        return (meilleure, meilleurScore);

       
    }
}