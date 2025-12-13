using System;
using System.Drawing;
using System.Windows.Forms;

namespace gsbMonolith.Forms
{
    partial class PatientsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label Title_label;
        private DataGridView dgvPatients;
        private Button BtnRefresh;
        private Button BtnAdd;
        private GroupBox groupBoxAdd;
        private TextBox txtFirstname;
        private TextBox txtName;
        private TextBox txtAge;
        private ComboBox cmbGender;
        private Label labelFirstname;
        private Label labelName;
        private Label labelAge;
        private Label labelGender;
        private Button BtnSave;
        private Button BtnDelete;
        private ToolStrip toolStrip;
        private ToolStripButton tsbNew;
        private ToolStripButton tsbSave;
        private ToolStripButton tsbDelete;
        private ToolStripButton tsbRefresh;
        private Panel mainPanel;
        private Panel detailsPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            toolStrip = new ToolStrip();
            tsbNew = new ToolStripButton();
            tsbSave = new ToolStripButton();
            tsbDelete = new ToolStripButton();
            tsbRefresh = new ToolStripButton();
            Title_label = new Label();
            dgvPatients = new DataGridView();
            BtnRefresh = new Button();
            BtnAdd = new Button();
            BtnDelete = new Button();
            groupBoxAdd = new GroupBox();
            txtFirstname = new TextBox();
            txtName = new TextBox();
            txtAge = new TextBox();
            cmbGender = new ComboBox();
            labelFirstname = new Label();
            labelName = new Label();
            labelAge = new Label();
            labelGender = new Label();
            BtnSave = new Button();
            mainPanel = new Panel();
            detailsPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            groupBoxAdd.SuspendLayout();
            toolStrip.SuspendLayout();
            mainPanel.SuspendLayout();
            detailsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip
            // 
            toolStrip.Items.AddRange(new ToolStripItem[] { tsbNew, tsbSave, tsbDelete, tsbRefresh });
            toolStrip.Location = new Point(0, 0);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new Size(1200, 25);
            toolStrip.TabIndex = 0;
            // 
            // tsbNew
            // 
            tsbNew.Name = "tsbNew";
            tsbNew.Size = new Size(85, 22);
            tsbNew.Text = "➕ Nouveau";
            tsbNew.Click += BtnAdd_Click;
            // 
            // tsbSave
            // 
            tsbSave.Enabled = false;
            tsbSave.Name = "tsbSave";
            tsbSave.Size = new Size(98, 22);
            tsbSave.Text = "💾 Enregistrer";
            tsbSave.Click += BtnSave_Click;
            // 
            // tsbDelete
            // 
            tsbDelete.Enabled = false;
            tsbDelete.Name = "tsbDelete";
            tsbDelete.Size = new Size(95, 22);
            tsbDelete.Text = "🗑 Supprimer";
            tsbDelete.Click += BtnDelete_Click;
            // 
            // tsbRefresh
            // 
            tsbRefresh.Name = "tsbRefresh";
            tsbRefresh.Size = new Size(89, 22);
            tsbRefresh.Text = "🔄 Rafraîchir";
            tsbRefresh.Click += BtnRefresh_Click;
            // 
            // Title_label
            // 
            Title_label.AutoSize = true;
            Title_label.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            Title_label.Location = new Point(20, 23);
            Title_label.Name = "Title_label";
            Title_label.Size = new Size(191, 25);
            Title_label.TabIndex = 5;
            Title_label.Text = "Gestion des patients";
            // 
            // dgvPatients
            // 
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.Dock = DockStyle.Fill;
            dgvPatients.Name = "dgvPatients";
            dgvPatients.ReadOnly = true;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.TabIndex = 4;
            dgvPatients.SelectionChanged += DgvPatients_SelectionChanged;
            // 
            // BtnRefresh
            // 
            BtnRefresh.Location = new Point(650, 28);
            BtnRefresh.Name = "BtnRefresh";
            BtnRefresh.Size = new Size(110, 34);
            BtnRefresh.TabIndex = 2;
            BtnRefresh.Text = "🔄 Rafraîchir";
            BtnRefresh.Click += BtnRefresh_Click;
            // 
            // BtnAdd
            // 
            BtnAdd.Location = new Point(520, 28);
            BtnAdd.Name = "BtnAdd";
            BtnAdd.Size = new Size(110, 34);
            BtnAdd.TabIndex = 1;
            BtnAdd.Text = "➕ Ajouter";
            BtnAdd.Click += BtnAdd_Click;
            // 
            // BtnDelete
            // 
            BtnDelete.Location = new Point(380, 28);
            BtnDelete.Name = "BtnDelete";
            BtnDelete.Size = new Size(110, 34);
            BtnDelete.TabIndex = 3;
            BtnDelete.Text = "🗑️ Supprimer";
            BtnDelete.Click += BtnDelete_Click;
            // 
            // mainPanel
            // 
            mainPanel.Controls.Add(dgvPatients);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 25);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(10);
            mainPanel.Size = new Size(820, 675);
            mainPanel.TabIndex = 1;
            // 
            // detailsPanel
            // 
            detailsPanel.BackColor = Color.WhiteSmoke;
            detailsPanel.Controls.Add(groupBoxAdd);
            detailsPanel.Dock = DockStyle.Right;
            detailsPanel.Enabled = false;
            detailsPanel.Location = new Point(820, 25);
            detailsPanel.Name = "detailsPanel";
            detailsPanel.Padding = new Padding(10);
            detailsPanel.Size = new Size(380, 675);
            detailsPanel.TabIndex = 2;
            // 
            // groupBoxAdd
            // 
            groupBoxAdd.Controls.Add(txtFirstname);
            groupBoxAdd.Controls.Add(txtName);
            groupBoxAdd.Controls.Add(txtAge);
            groupBoxAdd.Controls.Add(cmbGender);
            groupBoxAdd.Controls.Add(labelFirstname);
            groupBoxAdd.Controls.Add(labelName);
            groupBoxAdd.Controls.Add(labelAge);
            groupBoxAdd.Controls.Add(labelGender);
            groupBoxAdd.Controls.Add(BtnSave);
            groupBoxAdd.Dock = DockStyle.Fill;
            groupBoxAdd.Location = new Point(10, 10);
            groupBoxAdd.Name = "groupBoxAdd";
            groupBoxAdd.Padding = new Padding(10);
            groupBoxAdd.Size = new Size(360, 655);
            groupBoxAdd.TabIndex = 0;
            groupBoxAdd.TabStop = false;
            groupBoxAdd.Text = "Détails du patient";
            groupBoxAdd.Visible = false;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(120, 28);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(120, 25);
            txtFirstname.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.Location = new Point(120, 68);
            txtName.Name = "txtName";
            txtName.Size = new Size(120, 25);
            txtName.TabIndex = 1;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(320, 28);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(60, 25);
            txtAge.TabIndex = 2;
            // 
            // cmbGender
            // 
            cmbGender.Items.AddRange(new object[] { "H", "F" });
            cmbGender.Location = new Point(320, 68);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(120, 25);
            cmbGender.TabIndex = 3;
            // 
            // labelFirstname
            // 
            labelFirstname.Location = new Point(20, 32);
            labelFirstname.Name = "labelFirstname";
            labelFirstname.Size = new Size(100, 26);
            labelFirstname.TabIndex = 4;
            labelFirstname.Text = "Prénom :";
            // 
            // labelName
            // 
            labelName.Location = new Point(20, 71);
            labelName.Name = "labelName";
            labelName.Size = new Size(100, 26);
            labelName.TabIndex = 5;
            labelName.Text = "Nom :";
            // 
            // labelAge
            // 
            labelAge.Location = new Point(260, 32);
            labelAge.Name = "labelAge";
            labelAge.Size = new Size(100, 26);
            labelAge.TabIndex = 6;
            labelAge.Text = "Âge :";
            // 
            // labelGender
            // 
            labelGender.Location = new Point(260, 71);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(100, 26);
            labelGender.TabIndex = 7;
            labelGender.Text = "Genre :";
            // 
            // BtnSave
            // 
            BtnSave.Location = new Point(20, 116);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(110, 34);
            BtnSave.TabIndex = 8;
            BtnSave.Text = "💾 Enregistrer";
            BtnSave.Click += BtnSave_Click;
            // 
            // PatientsForm
            // 
            ClientSize = new Size(1200, 700);
            Controls.Add(mainPanel);
            Controls.Add(detailsPanel);
            Controls.Add(toolStrip);
            Name = "PatientsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des patients";
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            mainPanel.ResumeLayout(false);
            detailsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            groupBoxAdd.ResumeLayout(false);
            groupBoxAdd.PerformLayout();
            ResumeLayout(false);
            Title_label.Visible = false;
            BtnAdd.Visible = false;
            BtnRefresh.Visible = false;
            BtnDelete.Visible = false;
        }

    }
}
