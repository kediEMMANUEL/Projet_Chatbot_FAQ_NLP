namespace SmartFAQ.UI.Forms
{
    partial class FrmChat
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
            lblTitre = new Label();
            rtbConversation = new RichTextBox();
            txtQuestion = new TextBox();
            btnEnvoyer = new Button();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitre.Location = new Point(12, 27);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(361, 38);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "SmartFAQ - Assistant virtuel";
            // 
            // rtbConversation
            // 
            rtbConversation.Location = new Point(51, 138);
            rtbConversation.Name = "rtbConversation";
            rtbConversation.ReadOnly = true;
            rtbConversation.Size = new Size(452, 223);
            rtbConversation.TabIndex = 1;
            rtbConversation.Text = "";
            // 
            // txtQuestion
            // 
            txtQuestion.Location = new Point(51, 399);
            txtQuestion.Name = "txtQuestion";
            txtQuestion.Size = new Size(452, 27);
            txtQuestion.TabIndex = 2;
            txtQuestion.TextChanged += txtQuestion_TextChanged;
            txtQuestion.KeyDown += txtQuestion_KeyDown;
            // 
            // btnEnvoyer
            // 
            btnEnvoyer.Location = new Point(409, 462);
            btnEnvoyer.Name = "btnEnvoyer";
            btnEnvoyer.Size = new Size(94, 29);
            btnEnvoyer.TabIndex = 3;
            btnEnvoyer.Text = "Envoyer";
            btnEnvoyer.UseVisualStyleBackColor = true;
            btnEnvoyer.Click += btnEnvoyer_Click;
            // 
            // FrmChat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1006, 612);
            Controls.Add(btnEnvoyer);
            Controls.Add(txtQuestion);
            Controls.Add(rtbConversation);
            Controls.Add(lblTitre);
            Name = "FrmChat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SmartFAQ - Chatbot";
            Load += FrmChat_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private RichTextBox rtbConversation;
        private TextBox txtQuestion;
        private Button btnEnvoyer;
    }
}