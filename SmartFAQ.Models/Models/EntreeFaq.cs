using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartFAQ.Models
{
    public class EntreeFaq
    {
        public int IdFaq { get; set; }

        public string Question { get; set; } = string.Empty;

        public string Reponse { get; set; } = string.Empty;

        public string MotsCles { get; set; } = string.Empty;

        public string Categorie { get; set; } = string.Empty;

        public bool Actif { get; set; }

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
