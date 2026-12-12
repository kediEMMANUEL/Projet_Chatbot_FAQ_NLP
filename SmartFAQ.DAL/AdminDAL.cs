using SmartFAQ.Models.Models;


namespace SmartFAQ.DAL
{
    public class AdminDAL
    {
        private readonly SmartFAQContext _context;

        public AdminDAL(
            SmartFAQContext context)
        {
            _context = context;
        }

        public List<Admin> ObtenirTous()
        {
            return _context.Admins
                .OrderBy(a => a.NomUtilisateur)
                .ToList();
        }

        public Admin? ObtenirParId(int idAdmin)
        {
            return _context.Admins
                .FirstOrDefault(
                    a => a.IdAdmin == idAdmin);
        }

        public Admin? ObtenirParNomUtilisateur(
            string nomUtilisateur)
        {
            return _context.Admins
                .FirstOrDefault(
                    a => a.NomUtilisateur ==
                         nomUtilisateur);
        }

        public void Ajouter(Admin admin)
        {
            _context.Admins.Add(admin);

            _context.SaveChanges();
        }

        public void Modifier(Admin admin)
        {
            _context.Admins.Update(admin);

            _context.SaveChanges();
        }

        public void Supprimer(int idAdmin)
        {
            Admin? admin =
                _context.Admins
                .FirstOrDefault(
                    a => a.IdAdmin == idAdmin);

            if (admin != null)
            {
                _context.Admins.Remove(admin);

                _context.SaveChanges();
            }
        }
    }
}
