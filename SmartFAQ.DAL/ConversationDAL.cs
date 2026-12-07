using Microsoft.Data.SqlClient;
using SmartFAQ.Models;

namespace SmartFAQ.DAL
{
    public class ConversationDAL
    {
        public void Enregistrer(
        Guid sessionId,
        string question,
        ReponseChat reponse)
        {
            using SqlConnection connexion =
                Connexion.ObtenirConnexion();

            connexion.Open();

            string sql =
            @"INSERT INTO ConversationLogs
          (
              SessionId,
              QuestionUtilisateur,
              IdFaq,
              Score,
              Source,
              Reponse
          )
          VALUES
          (
              @SessionId,
              @QuestionUtilisateur,
              @IdFaq,
              @Score,
              @Source,
              @Reponse
          )";

            using SqlCommand commande =
                new SqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "@SessionId",
                sessionId);

            commande.Parameters.AddWithValue(
                "@QuestionUtilisateur",
                question);

            commande.Parameters.AddWithValue(
                "@IdFaq",
                (object?)reponse.IdFaq ?? DBNull.Value);

            commande.Parameters.AddWithValue(
                "@Score",
                reponse.Score);

            commande.Parameters.AddWithValue(
                "@Source",
                reponse.Source.ToString());

            commande.Parameters.AddWithValue(
                "@Reponse",
                reponse.Reponse);

            commande.ExecuteNonQuery();
        }
    }
}
