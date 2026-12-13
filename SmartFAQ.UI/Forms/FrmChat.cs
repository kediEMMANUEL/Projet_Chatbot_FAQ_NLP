using SmartFAQ.BLL.Services;
using SmartFAQ.DAL;
using SmartFAQ.Models;
using SmartFAQ.Services;


namespace SmartFAQ.UI.Forms
{
    public partial class FrmChat : Form
    {
        private readonly ChatbotService _chatbot;

        private readonly Guid _sessionId;

        public FrmChat()
        {
            InitializeComponent();

            SmartFAQContext contexte =
                new SmartFAQContextFactory()
                    .CreateDbContext([]);
            if (!contexte.Faqs.Any())
            {
                contexte.Faqs.AddRange(
                    new EntreeFaq
                    {
                        Question =
                            "Quelles sont vos heures d'ouverture ?",

                        Reponse =
                            "Nous sommes ouverts de 9h à 17h.",

                        MotsCles =
                            "heure heures horaire ouverture ouvre ouvrez ouvert fermeture",

                        Categorie =
                            "Général",

                        Actif = true
                    },

                    new EntreeFaq
                    {
                        Question =
                            "Comment puis-je réinitialiser mon mot de passe ?",

                        Reponse =
                            "Cliquez sur Mot de passe oublié à la page de connexion.",

                        MotsCles =
                            "mot passe password compte connexion accès réinitialiser oublier",

                        Categorie =
                            "Compte",

                        Actif = true
                    },

                    new EntreeFaq
                    {
                        Question =
                            "Quels modes de paiement acceptez-vous ?",

                        Reponse =
                            "Nous acceptons Visa, Mastercard et les virements bancaires.",

                        MotsCles =
                            "paiement payer visa mastercard carte crédit facture virement",

                        Categorie =
                            "Paiement",

                        Actif = true
                    });

                contexte.SaveChanges();
            }

            FaqDAL faqDal = new(contexte);
           
            MessageBox.Show($"FAQ trouvées : {contexte.Faqs.Count()}");



            ConversationDAL conversationDal =
                new(contexte);

            NlpClientSimule nlp =
                new();

            _chatbot =
                new ChatbotService(
                    faqDal,
                    conversationDal,
                    nlp,
                    0.15);

            _sessionId = Guid.NewGuid();

            MessageBox.Show(
    _chatbot.ObtenirSeuil().ToString());
        }

        private void FrmChat_Load(
            object sender,
            EventArgs e)
        {
            rtbConversation.AppendText("Bot : Bonjour ! Je suis SmartFAQ.\n");
           
            rtbConversation.AppendText("Bot : Posez votre question.\n\n");
            
        }

        private async void btnEnvoyer_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtQuestion.Text))

            {
                return;
            }

            string question =
                txtQuestion.Text.Trim();

            rtbConversation.AppendText($"Vous : {question}\n");

            txtQuestion.Clear();

            ReponseChat reponse =
                await _chatbot.RepondreAsync(
                    _sessionId,
                    question);

            rtbConversation.AppendText($"Bot : {reponse.Reponse}\n");

            rtbConversation.AppendText($"[{reponse.Source}]\n\n");

            rtbConversation.SelectionStart = rtbConversation.Text.Length;

            rtbConversation.ScrollToCaret();
        }

        private void txtQuestion_TextChanged(
            object sender,
            EventArgs e)
        {

        }

        private void txtQuestion_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                btnEnvoyer.PerformClick();
            }
        }
    }
}
