namespace SmartFAQ.UI.Forms
{
    partial class FrmConnexionAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblUtilisateur = new Label();
            txtUtilisateur = new TextBox();
            lblMotPasse = new Label();
            txtMotPasse = new TextBox();
            btnConnexion = new Button();
            SuspendLayout();
            // 
            // lblUtilisateur
            // 
            lblUtilisateur.AutoSize = true;
            lblUtilisateur.Location = new Point(24, 44);
            lblUtilisateur.Name = "lblUtilisateur";
            lblUtilisateur.Size = new Size(130, 20);
            lblUtilisateur.TabIndex = 0;
            lblUtilisateur.Text = "Nom d'utilisateur :";
            // 
            // txtUtilisateur
            // 
            txtUtilisateur.Location = new Point(175, 41);
            txtUtilisateur.Name = "txtUtilisateur";
            txtUtilisateur.Size = new Size(204, 27);
            txtUtilisateur.TabIndex = 1;
            txtUtilisateur.TextChanged += txtUtilisateur_TextChanged;
            // 
            // lblMotPasse
            // 
            lblMotPasse.AutoSize = true;
            lblMotPasse.Location = new Point(12, 128);
            lblMotPasse.Name = "lblMotPasse";
            lblMotPasse.Size = new Size(103, 20);
            lblMotPasse.TabIndex = 2;
            lblMotPasse.Text = "Mot de Passe :";
            // 
            // txtMotPasse
            // 
            txtMotPasse.Location = new Point(175, 121);
            txtMotPasse.Name = "txtMotPasse";
            txtMotPasse.Size = new Size(204, 27);
            txtMotPasse.TabIndex = 3;
            txtMotPasse.UseSystemPasswordChar = true;
            txtMotPasse.TextChanged += txtMotPasse_TextChanged;
            // 
            // btnConnexion
            // 
            btnConnexion.Location = new Point(331, 258);
            btnConnexion.Name = "btnConnexion";
            btnConnexion.Size = new Size(137, 29);
            btnConnexion.TabIndex = 4;
            btnConnexion.Text = "Connexion";
            btnConnexion.UseVisualStyleBackColor = true;
            btnConnexion.Click += btnConnexion_Click;
            // 
            // FrmConnexionAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnConnexion);
            Controls.Add(txtMotPasse);
            Controls.Add(lblMotPasse);
            Controls.Add(txtUtilisateur);
            Controls.Add(lblUtilisateur);
            Name = "FrmConnexionAdmin";
            Text = "FrmConnexionAdmin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUtilisateur;
        private TextBox txtUtilisateur;
        private Label lblMotPasse;
        private TextBox txtMotPasse;
        private Button btnConnexion;
    }
}