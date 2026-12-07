using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartFAQ.Models
{
    public class ReponseChat
    {
        public string Reponse { get; set; }

        public SourceReponse Source { get; set; }

        public double Score { get; set; }

        public int? IdFaq { get; set; }

        public ReponseChat(
            string reponse,
            SourceReponse source,
            double score,
            int? idFaq = null)
        {
            Reponse = reponse;
            Source = source;
            Score = score;
            IdFaq = idFaq;
        }
    }
}
