using SmartFAQ.Models.Models;
using System.ComponentModel.DataAnnotations;


namespace SmartFAQ.Models
{
    public class EntreeFaq
    {
        [Key]
        public int IdFaq { get; set; }

        public string Question { get; set; } = string.Empty;

        public string Reponse { get; set; } = string.Empty;

        public string MotsCles { get; set; } = string.Empty;

        public string Categorie { get; set; } = string.Empty;

        public bool Actif { get; set; }

        public ICollection<ConversationLog> Conversations { get; set; } = new List<ConversationLog>();

        public EntreeFaq()
        {

        }

        public EntreeFaq(
            int idFaq,
            string question,
            string reponse,
            string motsCles,
            string categorie,
            bool actif)
        {
            IdFaq = idFaq;
            Question = question;
            Reponse = reponse;
            MotsCles = motsCles;
            Categorie = categorie;
            Actif = actif;
        }
    }
}
