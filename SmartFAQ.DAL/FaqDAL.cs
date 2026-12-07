using Microsoft.Data.SqlClient;
using SmartFAQ.Models;

namespace SmartFAQ.DAL
{
    public class FaqDAL
    {
        // ==============================
        // Lire toutes les FAQ
        // ==============================
        public List<EntreeFaq> ObtenirToutes()
        {
            List<EntreeFaq> liste = new();

            using SqlConnection connexion =
                Connexion.ObtenirConnexion();

            connexion.Open();

            string sql =
                @"SELECT *
              FROM Faq
              ORDER BY Question";

            using SqlCommand commande =
                new SqlCommand(sql, connexion);

            using SqlDataReader lecteur =
                commande.ExecuteReader();

            while (lecteur.Read())
            {
                liste.Add(LireFaq(lecteur));
            }

            return liste;
        }

        // ==============================
        // Lire uniquement les FAQ actives
        // ==============================
        public List<EntreeFaq> ObtenirActives()
        {
            List<EntreeFaq> liste = new();

            using SqlConnection connexion =
                Connexion.ObtenirConnexion();

            connexion.Open();

            string sql =
                @"SELECT *
              FROM Faq
              WHERE Actif = 1";

            using SqlCommand commande =
                new SqlCommand(sql, connexion);

            using SqlDataReader lecteur =
                commande.ExecuteReader();

            while (lecteur.Read())
            {
                liste.Add(LireFaq(lecteur));
            }

            return liste;
        }

        // ==============================
        // Obtenir une FAQ par Id
        // ==============================
        public EntreeFaq? ObtenirParId(int idFaq)
        {
            using SqlConnection connexion =
                Connexion.ObtenirConnexion();

            connexion.Open();

            string sql =
                @"SELECT *
              FROM Faq
              WHERE IdFaq = @IdFaq";

            using SqlCommand commande =
                new SqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("@IdFaq", idFaq);

            using SqlDataReader lecteur =
                commande.ExecuteReader();

            if (lecteur.Read())
            {
                return LireFaq(lecteur);
            }

            return null;
        }

        // ==============================
        // Ajouter
        // ==============================
        public void Ajouter(EntreeFaq faq)
        {
            // code ajout
        }

        // ==============================
        // Modifier
        // ==============================
        public void Modifier(EntreeFaq faq)
        {
            // code modification
        }

        // ==============================
        // Désactiver
        // ==============================
        public void Desactiver(int idFaq)
        {
            // code désactivation
        }

        // ==============================
        // Méthode privée utilitaire
        // ==============================
        private EntreeFaq LireFaq(SqlDataReader lecteur)
        {
            return new EntreeFaq
            {
                IdFaq = Convert.ToInt32(lecteur["IdFaq"]),
                Question = lecteur["Question"].ToString()!,
                Reponse = lecteur["Reponse"].ToString()!,
                MotsCles = lecteur["MotsCles"]?.ToString() ?? "",
                Categorie = lecteur["Categorie"]?.ToString() ?? "",
                Actif = Convert.ToBoolean(lecteur["Actif"])
            };
        }
    }
}
