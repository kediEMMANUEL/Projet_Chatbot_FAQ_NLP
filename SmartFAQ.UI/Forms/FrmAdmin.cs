using SmartFAQ.DAL;
using SmartFAQ.Models;
using System.Text;
using System.IO;


namespace SmartFAQ.UI.Forms
{
    public partial class FrmAdmin : Form
    {
        private readonly SmartFAQContext _contexte;

        private readonly FaqDAL _faqDal;

        private EntreeFaq? _faqSelectionnee;

        private readonly ConversationDAL _conversationDal;
        public FrmAdmin()
        {
            InitializeComponent();
            _contexte = new SmartFAQContextFactory().CreateDbContext([]);

            _faqDal = new FaqDAL(_contexte);

            _conversationDal = new ConversationDAL(_contexte);

            ChargerFaqs();
            ChargerConversations();
            ChargerStatistiques();

        }

        private void ChargerFaqs()
        {
            dgvFaqs.DataSource = null;

            dgvFaqs.DataSource = _faqDal.ObtenirToutes();

        }

        private void ChargerConversations()
        {
            dgvConversations.DataSource = null;

            dgvConversations.DataSource =
                _conversationDal.ObtenirToutes();
        }


        private void dgvFaqs_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFaqs.CurrentRow == null)
                return;

            _faqSelectionnee =
                dgvFaqs.CurrentRow.DataBoundItem
                as EntreeFaq;

            if (_faqSelectionnee == null)
                return;

            txtQuestion.Text = _faqSelectionnee.Question;


            txtReponse.Text = _faqSelectionnee.Reponse;


            txtMotsCles.Text = _faqSelectionnee.MotsCles;


            txtCategorie.Text = _faqSelectionnee.Categorie;


            chkActif.Checked = _faqSelectionnee.Actif;

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            EntreeFaq faq =
               new()
               {
                   Question = txtQuestion.Text,
                   Reponse = txtReponse.Text,
                   MotsCles = txtMotsCles.Text,
                   Categorie = txtCategorie.Text,
                   Actif = chkActif.Checked
               };

            _faqDal.Ajouter(faq);

            ChargerFaqs();
            ChargerStatistiques();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (_faqSelectionnee == null)
                return;

            _faqSelectionnee.Question = txtQuestion.Text;


            _faqSelectionnee.Reponse = txtReponse.Text;


            _faqSelectionnee.MotsCles = txtMotsCles.Text;


            _faqSelectionnee.Categorie = txtCategorie.Text;


            _faqSelectionnee.Actif = chkActif.Checked;


            _faqDal.Modifier(_faqSelectionnee);


            ChargerFaqs();
            ChargerStatistiques();
        }

        private void btnDesactiver_Click(object sender, EventArgs e)
        {
            if (_faqSelectionnee == null)
                return;

            _faqDal.Desactiver(_faqSelectionnee.IdFaq);


            ChargerFaqs();
            ChargerStatistiques();
        }

        private void btnVider_Click(object sender, EventArgs e)
        {
            txtQuestion.Clear();

            txtReponse.Clear();

            txtMotsCles.Clear();

            txtCategorie.Clear();

            chkActif.Checked = true;

            _faqSelectionnee = null;
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            try
            {
                ChargerConversations();

                MessageBox.Show(
                    "Historique actualisé.",
                    "SmartFAQ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            ChargerStatistiques();
        }

        private void FrmAdmin_Load(object sender, EventArgs e)
        {
            ChargerFaqs();
            ChargerConversations();
        }

        private void ChargerStatistiques()
        {
            lblNbFaq.Text =
                $"Nombre FAQ : {_faqDal.ObtenirToutes().Count}";

            lblNbConversations.Text =
                $"Nombre conversations : {_conversationDal.CompterConversations()}";

            lblNbFaqReponses.Text =
                $"Réponses FAQ : {_conversationDal.CompterFaq()}";

            lblNbNlpReponses.Text =
                $"Réponses NLP : {_conversationDal.CompterNlp()}";
        }

        private void btnExporter_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog dialogue = new();

                dialogue.Filter =
                    "Fichier texte (*.txt)|*.txt";

                dialogue.FileName =
                    $"RapportSmartFAQ_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (dialogue.ShowDialog()
                    != DialogResult.OK)
                {
                    return;
                }

                StringBuilder rapport =
                    new();

                rapport.AppendLine(
                    "========== SMARTFAQ ==========");

                rapport.AppendLine();

                rapport.AppendLine(
                    $"Date : {DateTime.Now}");

                rapport.AppendLine();

                rapport.AppendLine(
                    "===== STATISTIQUES =====");

                rapport.AppendLine(
                    lblNbFaq.Text);

                rapport.AppendLine(
                    lblNbConversations.Text);

                rapport.AppendLine(
                    lblNbFaqReponses.Text);

                rapport.AppendLine(
                    lblNbNlpReponses.Text);

                rapport.AppendLine();

                rapport.AppendLine(
                    "===== FAQ =====");

                foreach (var faq in _faqDal.ObtenirToutes())
                {
                    rapport.AppendLine(
                        $"ID : {faq.IdFaq}");

                    rapport.AppendLine(
                        $"Question : {faq.Question}");

                    rapport.AppendLine(
                        $"Réponse : {faq.Reponse}");

                    rapport.AppendLine(
                        $"Mots clés : {faq.MotsCles}");

                    rapport.AppendLine(
                        $"Catégorie : {faq.Categorie}");

                    rapport.AppendLine(
                        $"Actif : {faq.Actif}");

                    rapport.AppendLine(
                        new string('-', 60));
                }

                rapport.AppendLine();

                rapport.AppendLine(
                    "===== CONVERSATIONS =====");

                foreach (var conversation
                         in _conversationDal.ObtenirToutes())
                {
                    rapport.AppendLine(
                        $"Date : {conversation.DateHeure}");

                    rapport.AppendLine(
                        $"Question : {conversation.QuestionUtilisateur}");

                    rapport.AppendLine(
                        $"Réponse : {conversation.Reponse}");

                    rapport.AppendLine(
                        $"Source : {conversation.Source}");

                    rapport.AppendLine(
                        $"Score : {conversation.Score}");

                    rapport.AppendLine(
                        new string('-', 60));
                }

                File.WriteAllText(
                    dialogue.FileName,
                    rapport.ToString());

                MessageBox.Show(
                    "Rapport exporté avec succès.",
                    "SmartFAQ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
