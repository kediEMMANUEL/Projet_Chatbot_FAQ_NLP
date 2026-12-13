using SmartFAQ.BLL.Interfaces;
using SmartFAQ.DAL;
using SmartFAQ.Models;

namespace SmartFAQ.BLL.Services;

public class ChatbotService
{
    private readonly FaqDAL _faqDal;

    private readonly ConversationDAL _conversationDal;

    private readonly INlpClient _nlpClient;

    private readonly FaqMatcher _matcher;

    private readonly double _seuil;

    private const string MessageParDefaut =
        "Je n'ai pas la réponse. Écrivez-nous à info@exemple.com.";

    public ChatbotService(
        FaqDAL faqDal,
        ConversationDAL conversationDal,
        INlpClient nlpClient,
        double seuil = 0.15)
    {
        _faqDal = faqDal;
        _conversationDal = conversationDal;
        _nlpClient = nlpClient;

        _matcher = new FaqMatcher();

        _seuil = seuil;
    }

    public double ObtenirSeuil()
    {
        return _seuil;
    }

    /// <summary>
    /// Recherche une réponse dans la FAQ,
    /// sinon tente le NLP,
    /// sinon retourne une réponse par défaut.
    /// </summary>
    public async Task<ReponseChat> RepondreAsync(
        Guid sessionId,
        string question,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(question) ||
            question.Trim().Length < 3)
        {
            return new ReponseChat(
                "Pouvez-vous préciser votre question ?",
                SourceReponse.Aucune,
                0);
        }

        var faqActives =
            _faqDal.ObtenirActives();

        var (entree, score) =
            _matcher.MeilleureReponse(
                question,
                faqActives);

        ReponseChat reponse;

        if (entree is not null &&
            score >= _seuil)
        {
            reponse = new ReponseChat(
                entree.Reponse,
                SourceReponse.FAQ,
                score,
                entree.IdFaq);
        }
        else
        {
            try
            {
                using var delai =
                    CancellationTokenSource
                    .CreateLinkedTokenSource(ct);

                delai.CancelAfter(
                    TimeSpan.FromSeconds(5));

                string? reponseNlp =
                    await _nlpClient.RepondreAsync(
                        question,
                        delai.Token);

                if (!string.IsNullOrWhiteSpace(
                    reponseNlp))
                {
                    reponse = new ReponseChat(
                        reponseNlp,
                        SourceReponse.NLP,
                        score);
                }
                else
                {
                    reponse = new ReponseChat(
                        MessageParDefaut,
                        SourceReponse.Aucune,
                        score);
                }
            }
            catch
            {
                reponse = new ReponseChat(
                    MessageParDefaut,
                    SourceReponse.Aucune,
                    score);
            }
        }

        try
        {
            _conversationDal.Enregistrer(
                sessionId,
                question,
                reponse);
        }
        catch
        {
            // Le chatbot continue même si la
            // journalisation échoue.
        }

        return reponse;
    }
}