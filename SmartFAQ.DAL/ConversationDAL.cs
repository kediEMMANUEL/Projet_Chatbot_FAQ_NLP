
using SmartFAQ.Models;
using SmartFAQ.Models.Models;

namespace SmartFAQ.DAL
{
    public class ConversationDAL
    {
        private readonly SmartFAQContext _context;

        public ConversationDAL(
            SmartFAQContext context)
        {
            _context = context;
        }

        public void Enregistrer(
            Guid sessionId,
            string question,
            ReponseChat reponse)
        {
            ConversationLog log =
                new()
                {
                    SessionId = sessionId,
                    DateHeure = DateTime.Now,
                    QuestionUtilisateur = question,
                    IdFaq = reponse.IdFaq,
                    Score = reponse.Score,
                    Source = reponse.Source.ToString(),
                    Reponse = reponse.Reponse
                };

            _context.ConversationLogs.Add(log);

            _context.SaveChanges();
        }

        public List<ConversationLog> ObtenirToutes()
        {
            return _context.ConversationLogs
                .OrderByDescending(c => c.DateHeure)
                .ToList();
        }

        public int CompterConversations()
        {
            return _context.ConversationLogs.Count();
        }

        public int CompterFaq()
        {
            return _context.ConversationLogs
                .Count(c => c.Source == "FAQ");
        }

        public int CompterNlp()
        {
            return _context.ConversationLogs
                .Count(c => c.Source == "NLP");
        }
    }
}
