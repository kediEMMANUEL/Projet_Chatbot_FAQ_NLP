using Microsoft.Data.SqlClient;
using SmartFAQ.Models;

namespace SmartFAQ.DAL
{
    public class FaqDAL
    {
        private readonly SmartFAQContext _context;

        public FaqDAL(SmartFAQContext context)
        {
            _context = context;
        }

        public List<EntreeFaq> ObtenirToutes()
        {
            return _context.Faqs
                .OrderBy(f => f.Question)
                .ToList();
        }

        public List<EntreeFaq> ObtenirActives()
        {
            return _context.Faqs
                .Where(f => f.Actif)
                .OrderBy(f => f.Question)
                .ToList();
        }

        public EntreeFaq? ObtenirParId(int idFaq)
        {
            return _context.Faqs
                .FirstOrDefault(
                    f => f.IdFaq == idFaq);
        }

        public void Ajouter(EntreeFaq faq)
        {
            _context.Faqs.Add(faq);

            _context.SaveChanges();
        }

        public void Modifier(EntreeFaq faq)
        {
            _context.Faqs.Update(faq);

            _context.SaveChanges();
        }

        public void Desactiver(int idFaq)
        {
            EntreeFaq? faq =
                _context.Faqs
                .FirstOrDefault(
                    f => f.IdFaq == idFaq);

            if (faq != null)
            {
                faq.Actif = false;

                _context.SaveChanges();
            }
        }
    }
}
