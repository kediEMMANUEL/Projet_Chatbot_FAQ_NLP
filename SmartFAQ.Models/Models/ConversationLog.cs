using System.ComponentModel.DataAnnotations;

namespace SmartFAQ.Models.Models
{
   public class ConversationLog
    {
        [Key]
        public int IdLog { get; set; }

        public Guid SessionId { get; set; }

        public DateTime DateHeure { get; set; } =
            DateTime.Now;

        public string QuestionUtilisateur { get; set; }
            = string.Empty;

        public int? IdFaq { get; set; }

        public double? Score { get; set; }

        public string Source { get; set; }
            = string.Empty;

        public string Reponse { get; set; }
            = string.Empty;

        // Relation EF Core
        public EntreeFaq? Faq { get; set; }
    }
}
