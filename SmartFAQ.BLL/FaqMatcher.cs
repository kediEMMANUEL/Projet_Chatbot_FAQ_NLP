using System.Globalization;
using System.Text;
using SmartFAQ.Models;

namespace SmartFAQ.BLL;

public class FaqMatcher
{
    private static readonly HashSet<string> MotsVides = new()
    {
        "le","la","les",
        "un","une","des",
        "de","du",
        "et","ou",
        "a","à",
        "je","tu","il",
        "elle","nous","vous",
        "est","sont",
        "que","qui","quoi",
        "quel","quelle",
        "quels","quelles",
        "comment",
        "pour",
        "en",
        "au",
        "aux"
    };

    public static HashSet<string> ExtraireMots(string texte)
    {
        StringBuilder sb = new();

        foreach (char c in texte
                     .ToLowerInvariant()
                     .Normalize(NormalizationForm.FormD))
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
            .Where(m =>
                m.Length > 1 &&
                !MotsVides.Contains(m))
            .ToHashSet();
    }

    public static double Similarite(
        string phrase1,
        string phrase2)
    {
        var mots1 = ExtraireMots(phrase1);

        var mots2 = ExtraireMots(phrase2);

        if (mots1.Count == 0 ||
            mots2.Count == 0)
        {
            return 0;
        }

        int communs =
            mots1.Intersect(mots2).Count();

        int total =
            mots1.Union(mots2).Count();

        return (double)communs / total;
    }

    public (EntreeFaq? entree, double score)
        MeilleureReponse(
            string question,
            IEnumerable<EntreeFaq> faq)
    {
        EntreeFaq? meilleure = null;

        double meilleurScore = 0;

        foreach (var entree in faq.Where(f => f.Actif))
        {
            double score =
                Similarite(
                    question,
                    entree.Question + " " +
                    entree.MotsCles);

            if (score > meilleurScore)
            {
                meilleurScore = score;
                meilleure = entree;
            }
        }

        return (meilleure, meilleurScore);
    }
}