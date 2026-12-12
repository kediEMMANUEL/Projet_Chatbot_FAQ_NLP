using SmartFAQ.DAL;
using SmartFAQ.Models.Models;


namespace SmartFAQ.BLL.Services
{
    public class AdminService
    {
        private readonly AdminDAL _adminDal;

        public AdminService(
            AdminDAL adminDal)
        {
            _adminDal = adminDal;
        }

        public void CreerAdministrateur(
            string nomUtilisateur,
            string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(
                nomUtilisateur))
            {
                throw new Exception(
                    "Le nom d'utilisateur est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(
                motDePasse))
            {
                throw new Exception(
                    "Le mot de passe est obligatoire.");
            }

            if (_adminDal.ObtenirParNomUtilisateur(
                nomUtilisateur) != null)
            {
                throw new Exception(
                    "Cet administrateur existe déjà.");
            }

            var resultat =
                MotDePasse.Hacher(
                    motDePasse);

            Admin admin =
                new()
                {
                    NomUtilisateur =
                        nomUtilisateur,

                    MotDePasseHash =
                        resultat.hash,

                    Sel =
                        resultat.sel
                };

            _adminDal.Ajouter(admin);
        }

        public Admin? Authentifier(
            string nomUtilisateur,
            string motDePasse)
        {
            Admin? admin =
                _adminDal.ObtenirParNomUtilisateur(
                    nomUtilisateur);

            if (admin == null)
            {
                return null;
            }

            bool estValide =
                MotDePasse.Verifier(
                    motDePasse,
                    admin.MotDePasseHash,
                    admin.Sel);

            return estValide
                ? admin
                : null;
        }

        public List<Admin> ObtenirTous()
        {
            return _adminDal.ObtenirTous();
        }
    }
}
