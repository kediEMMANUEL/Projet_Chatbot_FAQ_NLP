namespace SmartFAQ.Web.Models
{
    public class LoginViewModel
    {
        public string NomUtilisateur
        {
            get;
            set;
        } = string.Empty;

        public string MotPasse
        {
            get;
            set;
        } = string.Empty;

        public string MessageErreur
        {
            get;
            set;
        } = string.Empty;
    }
}
