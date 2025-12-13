namespace gsbMonolith.Forms
{
    partial class UserForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            Firstname_label = new Label();
            Role_label = new Label();
            Email_label = new Label();
            BtnPatients = new Button();
            BtnPrescriptions = new Button();
            BtnMedicines = new Button();
            Logout_button = new Button();
            dgvUsers = new DataGridView();
            gbModifyUser = new GroupBox();
            lblNom = new Label();
            lblPrenom = new Label();
            lblEmail = new Label();
            lblPassword = new Label();
            lblRole = new Label();
            txtNom = new TextBox();
            txtPrenom = new TextBox();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            chkRole = new CheckBox();
            btnSaveUser = new Button();
            btnNewUser = new Button();
            btnDeleteUser = new Button();
            mainPanel = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            detailsPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            gbModifyUser.SuspendLayout();
            mainPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            detailsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // Firstname_label
            // 
            Firstname_label.AutoSize = true;
            Firstname_label.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Firstname_label.Location = new Point(16, 59);
            Firstname_label.Name = "Firstname_label";
            Firstname_label.Size = new Size(130, 21);
            Firstname_label.TabIndex = 0;
            Firstname_label.Text = "Firstname_label";
            // 
            // Role_label
            // 
            Role_label.AutoSize = true;
            Role_label.Location = new Point(13, 98);
            Role_label.Name = "Role_label";
            Role_label.Size = new Size(34, 17);
            Role_label.TabIndex = 1;
            Role_label.Text = "Role";
            // 
            // Email_label
            // 
            Email_label.AutoSize = true;
            Email_label.Location = new Point(13, 127);
            Email_label.Name = "Email_label";
            Email_label.Size = new Size(39, 17);
            Email_label.TabIndex = 2;
            Email_label.Text = "Email";
            // 
            // BtnPatients
            // 
            BtnPatients.Font = new Font("Segoe UI", 10F);
            BtnPatients.Location = new Point(3, 3);
            BtnPatients.Name = "BtnPatients";
            BtnPatients.Size = new Size(123, 80);
            BtnPatients.TabIndex = 3;
            BtnPatients.Text = "👩‍⚕️ Gérer les patients";
            BtnPatients.UseVisualStyleBackColor = true;
            BtnPatients.Click += BtnPatients_Click;
            // 
            // BtnPrescriptions
            // 
            BtnPrescriptions.Font = new Font("Segoe UI", 10F);
            BtnPrescriptions.Location = new Point(139, 3);
            BtnPrescriptions.Name = "BtnPrescriptions";
            BtnPrescriptions.Size = new Size(123, 80);
            BtnPrescriptions.TabIndex = 4;
            BtnPrescriptions.Text = "💊 Gérer les prescriptions";
            BtnPrescriptions.UseVisualStyleBackColor = true;
            BtnPrescriptions.Click += BtnPrescriptions_Click;
            // 
            // BtnMedicines
            // 
            BtnMedicines.Font = new Font("Segoe UI", 10F);
            BtnMedicines.Location = new Point(275, 3);
            BtnMedicines.Name = "BtnMedicines";
            BtnMedicines.Size = new Size(115, 80);
            BtnMedicines.TabIndex = 5;
            BtnMedicines.Text = "\U0001f9ea Gérer les médicaments";
            BtnMedicines.UseVisualStyleBackColor = true;
            BtnMedicines.Click += BtnMedicines_Click;
            // 
            // Logout_button
            // 
            Logout_button.BackColor = Color.Crimson;
            Logout_button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Logout_button.ForeColor = SystemColors.ControlLightLight;
            Logout_button.Location = new Point(291, 12);
            Logout_button.Name = "Logout_button";
            Logout_button.Size = new Size(120, 40);
            Logout_button.TabIndex = 7;
            Logout_button.Text = "Déconnexion";
            Logout_button.UseVisualStyleBackColor = false;
            Logout_button.Click += Logout_button_Click;
            // 
            // dgvUsers
            // 
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.Fixed3D;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(12, 264);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.Size = new Size(394, 271);
            dgvUsers.TabIndex = 8;
            dgvUsers.Visible = false;
            dgvUsers.DataBindingComplete += DgvUsers_DataBindingComplete;
            dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;
            // 
            // gbModifyUser
            // 
            gbModifyUser.Controls.Add(lblNom);
            gbModifyUser.Controls.Add(lblPrenom);
            gbModifyUser.Controls.Add(lblEmail);
            gbModifyUser.Controls.Add(lblPassword);
            gbModifyUser.Controls.Add(lblRole);
            gbModifyUser.Controls.Add(txtNom);
            gbModifyUser.Controls.Add(txtPrenom);
            gbModifyUser.Controls.Add(txtEmail);
            gbModifyUser.Controls.Add(txtPassword);
            gbModifyUser.Controls.Add(chkRole);
            gbModifyUser.Controls.Add(btnSaveUser);
            gbModifyUser.Controls.Add(btnNewUser);
            gbModifyUser.Dock = DockStyle.Fill;
            gbModifyUser.Location = new Point(10, 10);
            gbModifyUser.Name = "gbModifyUser";
            gbModifyUser.Size = new Size(360, 594);
            gbModifyUser.TabIndex = 9;
            gbModifyUser.TabStop = false;
            gbModifyUser.Text = "Modifier / Ajouter un utilisateur";
            // 
            // lblNom
            // 
            lblNom.Location = new Point(21, 180);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(100, 26);
            lblNom.TabIndex = 0;
            lblNom.Text = "Nom :";
            // 
            // lblPrenom
            // 
            lblPrenom.Location = new Point(21, 226);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(100, 26);
            lblPrenom.TabIndex = 1;
            lblPrenom.Text = "Prénom :";
            // 
            // lblEmail
            // 
            lblEmail.Location = new Point(21, 273);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(100, 26);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email :";
            // 
            // lblPassword
            // 
            lblPassword.Location = new Point(21, 319);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(100, 26);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Mot de passe :";
            // 
            // lblRole
            // 
            lblRole.Location = new Point(21, 365);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(100, 26);
            lblRole.TabIndex = 4;
            lblRole.Text = "Administrateur :";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(127, 180);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(184, 25);
            txtNom.TabIndex = 5;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(127, 226);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(184, 25);
            txtPrenom.TabIndex = 6;
            txtPrenom.TextChanged += txtPrenom_TextChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(127, 273);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(184, 25);
            txtEmail.TabIndex = 7;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(127, 319);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(184, 25);
            txtPassword.TabIndex = 8;
            // 
            // chkRole
            // 
            chkRole.Location = new Point(127, 365);
            chkRole.Name = "chkRole";
            chkRole.Size = new Size(37, 30);
            chkRole.TabIndex = 9;
            // 
            // btnSaveUser
            // 
            btnSaveUser.BackColor = Color.CornflowerBlue;
            btnSaveUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveUser.Location = new Point(21, 406);
            btnSaveUser.Name = "btnSaveUser";
            btnSaveUser.Size = new Size(290, 40);
            btnSaveUser.TabIndex = 10;
            btnSaveUser.Text = "💾 Enregistrer";
            btnSaveUser.UseVisualStyleBackColor = false;
            btnSaveUser.Click += BtnSaveUser_Click;
            // 
            // btnNewUser
            // 
            btnNewUser.BackColor = Color.ForestGreen;
            btnNewUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNewUser.Location = new Point(361, 168);
            btnNewUser.Name = "btnNewUser";
            btnNewUser.Size = new Size(140, 40);
            btnNewUser.TabIndex = 11;
            btnNewUser.Text = "➕ Nouveau";
            btnNewUser.UseVisualStyleBackColor = false;
            btnNewUser.Click += BtnNewUser_Click;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.BackColor = Color.LightCoral;
            btnDeleteUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteUser.ForeColor = SystemColors.Control;
            btnDeleteUser.Location = new Point(12, 541);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(395, 40);
            btnDeleteUser.TabIndex = 12;
            btnDeleteUser.Text = "🗑️ Supprimer";
            btnDeleteUser.UseVisualStyleBackColor = false;
            btnDeleteUser.Click += BtnDeleteUser_Click;
            // 
            // mainPanel
            // 
            mainPanel.Controls.Add(tableLayoutPanel1);
            mainPanel.Controls.Add(dgvUsers);
            mainPanel.Controls.Add(Logout_button);
            mainPanel.Controls.Add(Email_label);
            mainPanel.Controls.Add(Role_label);
            mainPanel.Controls.Add(Firstname_label);
            mainPanel.Controls.Add(btnDeleteUser);
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(10);
            mainPanel.Size = new Size(424, 614);
            mainPanel.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 121F));
            tableLayoutPanel1.Controls.Add(BtnPatients, 0, 0);
            tableLayoutPanel1.Controls.Add(BtnMedicines, 2, 0);
            tableLayoutPanel1.Controls.Add(BtnPrescriptions, 1, 0);
            tableLayoutPanel1.Location = new Point(13, 175);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(394, 86);
            tableLayoutPanel1.TabIndex = 9;
            // 
            // detailsPanel
            // 
            detailsPanel.Controls.Add(gbModifyUser);
            detailsPanel.Dock = DockStyle.Right;
            detailsPanel.Location = new Point(420, 0);
            detailsPanel.Name = "detailsPanel";
            detailsPanel.Padding = new Padding(10);
            detailsPanel.Size = new Size(380, 614);
            detailsPanel.TabIndex = 2;
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(800, 614);
            Controls.Add(mainPanel);
            Controls.Add(detailsPanel);
            MinimumSize = new Size(816, 653);
            Name = "UserForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Espace utilisateur GSB";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            gbModifyUser.ResumeLayout(false);
            gbModifyUser.PerformLayout();
            mainPanel.ResumeLayout(false);
            mainPanel.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            detailsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label Firstname_label;
        private Label Role_label;
        private Label Email_label;
        private Button BtnPatients;
        private Button BtnPrescriptions;
        private Button BtnMedicines;
        private Button Logout_button;
        private DataGridView dgvUsers;
        private GroupBox gbModifyUser;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private CheckBox chkRole;
        private Button btnSaveUser;
        private Button btnNewUser;
        private Button btnDeleteUser;
        private Label lblNom;
        private Label lblPrenom;
        private Label lblEmail;
        private Label lblPassword;
        private Label lblRole;
        private Panel mainPanel;
        private Panel detailsPanel;
        private TableLayoutPanel tableLayoutPanel1;
    }
}
