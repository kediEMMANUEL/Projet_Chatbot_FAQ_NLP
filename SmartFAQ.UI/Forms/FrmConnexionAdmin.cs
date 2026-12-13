using SmartFAQ.BLL.Services;
using SmartFAQ.DAL;


namespace SmartFAQ.UI.Forms
{
    public partial class FrmConnexionAdmin : Form
    {
        private readonly AdminService _adminService;
        public FrmConnexionAdmin()
        {
            InitializeComponent();

            txtMotPasse.UseSystemPasswordChar = true;

            SmartFAQContext contexte =
                new SmartFAQContextFactory()
                    .CreateDbContext([]);

            AdminDAL adminDal = new(contexte);
            

            _adminService = new AdminService(adminDal);
          

        }

        private void txtUtilisateur_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMotPasse_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            string utilisateur =
                txtUtilisateur.Text.Trim();

            string motPasse =
                txtMotPasse.Text;

            var admin =
                _adminService.Authentifier(
                    utilisateur,
                    motPasse);

            if (admin != null)
            {
                MessageBox.Show(
                    "Connexion réussie.",
                    "SmartFAQ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                FrmAdmin frmAdmin =
                    new FrmAdmin();

                frmAdmin.Show();

                Hide();
            }
            else
            {
                MessageBox.Show(
                    "Nom d'utilisateur ou mot de passe invalide.",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
