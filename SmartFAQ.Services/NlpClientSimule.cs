using SmartFAQ.BLL.Interfaces;

namespace SmartFAQ.Services
{
    public class NlpClientSimule : INlpClient
    {
        public async Task<string?> RepondreAsync(
        string question,
        CancellationToken ct = default)
        {
            await Task.Delay(
                500,
                ct);

            question =
                question.ToLowerInvariant();

            if (question.Contains("bitcoin"))
            {
                return
                    "Nous n'acceptons pas les cryptomonnaies.";
            }

            if (question.Contains("livraison"))
            {
                return
                    "La livraison est habituellement effectuée dans un délai de 3 à 5 jours ouvrables.";
            }

            if (question.Contains("remboursement"))
            {
                return
                    "Les remboursements sont possibles dans les 30 jours suivant l'achat.";
            }

            return null;
        }
    }
}
