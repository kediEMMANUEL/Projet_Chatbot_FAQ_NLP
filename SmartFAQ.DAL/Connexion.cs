using Microsoft.Data.SqlClient;

namespace SmartFAQ.DAL
{
    public static class Connexion
    {
        private static readonly string chaineConnexion =
            @"Server=.\SQLEXPRESS;
              Database=SmartFAQDB;
              Trusted_Connection=True;
              TrustServerCertificate=True";

        public static SqlConnection ObtenirConnexion()
        {
            return new SqlConnection(chaineConnexion);
        }
    }
}
