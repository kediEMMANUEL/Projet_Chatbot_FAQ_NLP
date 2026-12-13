namespace SmartFAQ.UI.Forms
{
    partial class FrmAdmin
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
            dgvFaqs = new DataGridView();
            label1 = new Label();
            txtQuestion = new TextBox();
            txtMotsCles = new TextBox();
            txtReponse = new TextBox();
            txtCategorie = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            chkActif = new CheckBox();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnDesactiver = new Button();
            btnVider = new Button();
            tabControl1 = new TabControl();
            tabFaqs = new TabPage();
            tabConversations = new TabPage();
            dgvConversations = new DataGridView();
            btnActualiser = new Button();
            grpStatistiques = new GroupBox();
            lblNbNlpReponses = new Label();
            lblNbFaqReponses = new Label();
            lblNbConversations = new Label();
            lblNbFaq = new Label();
            btnExporter = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFaqs).BeginInit();
            tabControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConversations).BeginInit();
            grpStatistiques.SuspendLayout();
            SuspendLayout();
            // 
            // dgvFaqs
            // 
            dgvFaqs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFaqs.Location = new Point(12, 12);
            dgvFaqs.Name = "dgvFaqs";
            dgvFaqs.RowHeadersWidth = 51;
            dgvFaqs.Size = new Size(386, 260);
            dgvFaqs.TabIndex = 0;
            dgvFaqs.SelectionChanged += dgvFaqs_SelectionChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 320);
            label1.Name = "label1";
            label1.Size = new Size(154, 20);
            label1.TabIndex = 1;
            label1.Text = "Posez votre Question :";
            // 
            // txtQuestion
            // 
            txtQuestion.Location = new Point(183, 313);
            txtQuestion.Name = "txtQuestion";
            txtQuestion.Size = new Size(333, 27);
            txtQuestion.TabIndex = 2;
            // 
            // txtMotsCles
            // 
            txtMotsCles.Location = new Point(195, 405);
            txtMotsCles.Name = "txtMotsCles";
            txtMotsCles.Size = new Size(333, 27);
            txtMotsCles.TabIndex = 3;
            // 
            // txtReponse
            // 
            txtReponse.Location = new Point(183, 362);
            txtReponse.Multiline = true;
            txtReponse.Name = "txtReponse";
            txtReponse.Size = new Size(333, 27);
            txtReponse.TabIndex = 4;
            // 
            // txtCategorie
            // 
            txtCategorie.Location = new Point(183, 471);
            txtCategorie.Name = "txtCategorie";
            txtCategorie.Size = new Size(333, 27);
            txtCategorie.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 369);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 6;
            label2.Text = "Reponse  :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 408);
            label3.Name = "label3";
            label3.Size = new Size(168, 20);
            label3.TabIndex = 7;
            label3.Text = "Saisissez des Mots Cles :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 474);
            label4.Name = "label4";
            label4.Size = new Size(81, 20);
            label4.TabIndex = 8;
            label4.Text = "Categorie :";
            // 
            // chkActif
            // 
            chkActif.AutoSize = true;
            chkActif.Location = new Point(183, 540);
            chkActif.Name = "chkActif";
            chkActif.Size = new Size(62, 24);
            chkActif.TabIndex = 9;
            chkActif.Text = "Actif";
            chkActif.UseVisualStyleBackColor = true;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(12, 612);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(94, 29);
            btnAjouter.TabIndex = 10;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Location = new Point(162, 612);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(94, 29);
            btnModifier.TabIndex = 11;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnDesactiver
            // 
            btnDesactiver.Location = new Point(293, 612);
            btnDesactiver.Name = "btnDesactiver";
            btnDesactiver.Size = new Size(94, 29);
            btnDesactiver.TabIndex = 12;
            btnDesactiver.Text = "Desactiver";
            btnDesactiver.UseVisualStyleBackColor = true;
            btnDesactiver.Click += btnDesactiver_Click;
            // 
            // btnVider
            // 
            btnVider.Location = new Point(434, 612);
            btnVider.Name = "btnVider";
            btnVider.Size = new Size(94, 29);
            btnVider.TabIndex = 13;
            btnVider.Text = "Vider";
            btnVider.UseVisualStyleBackColor = true;
            btnVider.Click += btnVider_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabFaqs);
            tabControl1.Controls.Add(tabConversations);
            tabControl1.Location = new Point(536, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(390, 188);
            tabControl1.TabIndex = 14;
            // 
            // tabFaqs
            // 
            tabFaqs.Location = new Point(4, 29);
            tabFaqs.Name = "tabFaqs";
            tabFaqs.Padding = new Padding(3);
            tabFaqs.Size = new Size(382, 155);
            tabFaqs.TabIndex = 0;
            tabFaqs.Text = "FAQ";
            tabFaqs.UseVisualStyleBackColor = true;
            // 
            // tabConversations
            // 
            tabConversations.Location = new Point(4, 29);
            tabConversations.Name = "tabConversations";
            tabConversations.Padding = new Padding(3);
            tabConversations.Size = new Size(382, 155);
            tabConversations.TabIndex = 1;
            tabConversations.Text = "Historique";
            tabConversations.UseVisualStyleBackColor = true;
            // 
            // dgvConversations
            // 
            dgvConversations.AllowUserToResizeRows = false;
            dgvConversations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConversations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConversations.Location = new Point(540, 206);
            dgvConversations.Name = "dgvConversations";
            dgvConversations.ReadOnly = true;
            dgvConversations.RowHeadersWidth = 51;
            dgvConversations.Size = new Size(384, 183);
            dgvConversations.TabIndex = 15;
            // 
            // btnActualiser
            // 
            btnActualiser.Location = new Point(670, 612);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(94, 29);
            btnActualiser.TabIndex = 16;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // grpStatistiques
            // 
            grpStatistiques.Controls.Add(lblNbNlpReponses);
            grpStatistiques.Controls.Add(lblNbFaqReponses);
            grpStatistiques.Controls.Add(lblNbConversations);
            grpStatistiques.Controls.Add(lblNbFaq);
            grpStatistiques.Location = new Point(540, 405);
            grpStatistiques.Name = "grpStatistiques";
            grpStatistiques.Size = new Size(386, 180);
            grpStatistiques.TabIndex = 17;
            grpStatistiques.TabStop = false;
            grpStatistiques.Text = "Statistiques";
            // 
            // lblNbNlpReponses
            // 
            lblNbNlpReponses.AutoSize = true;
            lblNbNlpReponses.Location = new Point(28, 139);
            lblNbNlpReponses.Name = "lblNbNlpReponses";
            lblNbNlpReponses.Size = new Size(121, 20);
            lblNbNlpReponses.TabIndex = 3;
            lblNbNlpReponses.Text = "Réponses NLP : 0";
            // 
            // lblNbFaqReponses
            // 
            lblNbFaqReponses.AutoSize = true;
            lblNbFaqReponses.Location = new Point(27, 108);
            lblNbFaqReponses.Name = "lblNbFaqReponses";
            lblNbFaqReponses.Size = new Size(122, 20);
            lblNbFaqReponses.TabIndex = 2;
            lblNbFaqReponses.Text = "Réponses FAQ : 0";
            // 
            // lblNbConversations
            // 
            lblNbConversations.AutoSize = true;
            lblNbConversations.Location = new Point(27, 73);
            lblNbConversations.Name = "lblNbConversations";
            lblNbConversations.Size = new Size(177, 20);
            lblNbConversations.TabIndex = 1;
            lblNbConversations.Text = "Nombre conversations : 0";
            // 
            // lblNbFaq
            // 
            lblNbFaq.AutoSize = true;
            lblNbFaq.Location = new Point(28, 43);
            lblNbFaq.Name = "lblNbFaq";
            lblNbFaq.Size = new Size(114, 20);
            lblNbFaq.TabIndex = 0;
            lblNbFaq.Text = "Nombre FAQ : 0";
            // 
            // btnExporter
            // 
            btnExporter.Location = new Point(12, 661);
            btnExporter.Name = "btnExporter";
            btnExporter.Size = new Size(154, 29);
            btnExporter.TabIndex = 18;
            btnExporter.Text = "Exporter rapport";
            btnExporter.UseVisualStyleBackColor = true;
            btnExporter.Click += btnExporter_Click;
            // 
            // FrmAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1032, 702);
            Controls.Add(btnExporter);
            Controls.Add(grpStatistiques);
            Controls.Add(btnActualiser);
            Controls.Add(dgvConversations);
            Controls.Add(tabControl1);
            Controls.Add(btnVider);
            Controls.Add(btnDesactiver);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(chkActif);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtCategorie);
            Controls.Add(txtReponse);
            Controls.Add(txtMotsCles);
            Controls.Add(txtQuestion);
            Controls.Add(label1);
            Controls.Add(dgvFaqs);
            Name = "FrmAdmin";
            Text = "SMARTFAQ ADMIN ";
            Load += FrmAdmin_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFaqs).EndInit();
            tabControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvConversations).EndInit();
            grpStatistiques.ResumeLayout(false);
            grpStatistiques.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvFaqs;
        private Label label1;
        private TextBox txtQuestion;
        private TextBox txtMotsCles;
        private TextBox txtReponse;
        private TextBox txtCategorie;
        private Label label2;
        private Label label3;
        private Label label4;
        private CheckBox chkActif;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnDesactiver;
        private Button btnVider;
        private TabControl tabControl1;
        private TabPage tabFaqs;
        private TabPage tabConversations;
        private DataGridView dgvConversations;
        private Button btnActualiser;
        private GroupBox grpStatistiques;
        private Label lblNbNlpReponses;
        private Label lblNbFaqReponses;
        private Label lblNbConversations;
        private Label lblNbFaq;
        private Button btnExporter;
    }
}