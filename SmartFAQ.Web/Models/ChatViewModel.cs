namespace SmartFAQ.Web.Models
{
    public class ChatViewModel
    {
        public string Question { get; set; } = string.Empty;


        public string Reponse { get; set; } = string.Empty;
        

        public string Source { get; set; } = string.Empty;
        public List<string> Historique { get; set; } = new();


    }
}
