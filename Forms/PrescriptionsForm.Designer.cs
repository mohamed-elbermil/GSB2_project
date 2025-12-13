using System.Drawing;
using System.Windows.Forms;

namespace gsbMonolith.Forms
{
    partial class PrescriptionsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            toolStrip = new ToolStrip();
            tsbNew = new ToolStripButton();
            tsbSave = new ToolStripButton();
            tsbDelete = new ToolStripButton();
            tsbExportPdf = new ToolStripButton();
            tsbRefresh = new ToolStripButton();
            mainPanel = new Panel();
            dgvPrescriptions = new DataGridView();
            searchPanel = new Panel();
            lblSearch = new Label();
            txtSearchPatient = new TextBox();
            detailsPanel = new Panel();
            lblStatusMessage = new Label();
            detailsGroupBox = new GroupBox();
            medicinesButtonsPanel = new Panel();
            btnAddMedicine = new Button();
            btnEditMedicine = new Button();
            btnRemoveMedicine = new Button();
            dgvMedicines = new DataGridView();
            lblMedicines = new Label();
            txtComment = new TextBox();
            lblComment = new Label();
            dtpValidity = new DateTimePicker();
            lblValidity = new Label();
            cmbPatients = new ComboBox();
            lblPatient = new Label();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            toolStrip.SuspendLayout();
            mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrescriptions).BeginInit();
            searchPanel.SuspendLayout();
            detailsPanel.SuspendLayout();
            detailsGroupBox.SuspendLayout();
            medicinesButtonsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).BeginInit();
            SuspendLayout();
            // 
            // toolStrip
            // 
            toolStrip.Items.AddRange(new ToolStripItem[] { tsbNew, tsbSave, tsbDelete, tsbExportPdf, tsbRefresh });
            toolStrip.Location = new Point(0, 0);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new Size(1200, 25);
            toolStrip.TabIndex = 0;
            // 
            // tsbNew
            // 
            tsbNew.Name = "tsbNew";
            tsbNew.Size = new Size(159, 22);
            tsbNew.Text = "➕ Nouvelle prescription";
            tsbNew.Click += BtnNew_Click;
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
            // tsbExportPdf
            // 
            tsbExportPdf.Enabled = false;
            tsbExportPdf.Name = "tsbExportPdf";
            tsbExportPdf.Size = new Size(98, 22);
            tsbExportPdf.Text = "📄 Export PDF";
            tsbExportPdf.Click += BtnExportPdf_Click;
            // 
            // tsbRefresh
            // 
            tsbRefresh.Name = "tsbRefresh";
            tsbRefresh.Size = new Size(89, 22);
            tsbRefresh.Text = "🔄 Rafraîchir";
            tsbRefresh.Click += BtnRefresh_Click;
            // 
            // mainPanel
            // 
            mainPanel.Controls.Add(dgvPrescriptions);
            mainPanel.Controls.Add(searchPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 25);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(10);
            mainPanel.Size = new Size(820, 675);
            mainPanel.TabIndex = 0;
            // 
            // dgvPrescriptions
            // 
            dgvPrescriptions.AllowUserToAddRows = false;
            dgvPrescriptions.AllowUserToDeleteRows = false;
            dgvPrescriptions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPrescriptions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrescriptions.BackgroundColor = Color.White;
            dgvPrescriptions.Location = new Point(0, 0);
            dgvPrescriptions.MultiSelect = false;
            dgvPrescriptions.Name = "dgvPrescriptions";
            dgvPrescriptions.ReadOnly = true;
            dgvPrescriptions.RowHeadersVisible = false;
            dgvPrescriptions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrescriptions.Size = new Size(860, 725);
            dgvPrescriptions.TabIndex = 0;
            dgvPrescriptions.CellClick += DgvPrescriptions_CellClick;
            dgvPrescriptions.CellDoubleClick += DgvPrescriptions_CellDoubleClick;
            dgvPrescriptions.SelectionChanged += DgvPrescriptions_SelectionChanged;
            // 
            // searchPanel
            // 
            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtSearchPatient);
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Location = new Point(10, 10);
            searchPanel.Name = "searchPanel";
            searchPanel.Size = new Size(800, 40);
            searchPanel.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F);
            lblSearch.Location = new Point(10, 12);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(144, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "🔍 Rechercher un patient :";
            // 
            // txtSearchPatient
            // 
            txtSearchPatient.Location = new Point(180, 10);
            txtSearchPatient.Name = "txtSearchPatient";
            txtSearchPatient.Size = new Size(300, 25);
            txtSearchPatient.TabIndex = 1;
            txtSearchPatient.TextChanged += TxtSearchPatient_TextChanged;
            // 
            // detailsPanel
            // 
            detailsPanel.BackColor = Color.WhiteSmoke;
            detailsPanel.Controls.Add(lblStatusMessage);
            detailsPanel.Controls.Add(detailsGroupBox);
            detailsPanel.Dock = DockStyle.Right;
            detailsPanel.Enabled = false;
            detailsPanel.Location = new Point(820, 25);
            detailsPanel.Name = "detailsPanel";
            detailsPanel.Padding = new Padding(10);
            detailsPanel.Size = new Size(380, 675);
            detailsPanel.TabIndex = 1;
            // 
            // lblStatusMessage
            // 
            lblStatusMessage.Dock = DockStyle.Bottom;
            lblStatusMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatusMessage.ForeColor = Color.Green;
            lblStatusMessage.Location = new Point(10, 635);
            lblStatusMessage.Name = "lblStatusMessage";
            lblStatusMessage.Size = new Size(360, 30);
            lblStatusMessage.TabIndex = 0;
            lblStatusMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblStatusMessage.Visible = false;
            // 
            // detailsGroupBox
            // 
            detailsGroupBox.Controls.Add(medicinesButtonsPanel);
            detailsGroupBox.Controls.Add(dgvMedicines);
            detailsGroupBox.Controls.Add(lblMedicines);
            detailsGroupBox.Controls.Add(txtComment);
            detailsGroupBox.Controls.Add(lblComment);
            detailsGroupBox.Controls.Add(dtpValidity);
            detailsGroupBox.Controls.Add(lblValidity);
            detailsGroupBox.Controls.Add(cmbPatients);
            detailsGroupBox.Controls.Add(lblPatient);
            detailsGroupBox.Dock = DockStyle.Fill;
            detailsGroupBox.Location = new Point(10, 10);
            detailsGroupBox.Name = "detailsGroupBox";
            detailsGroupBox.Padding = new Padding(10);
            detailsGroupBox.Size = new Size(360, 655);
            detailsGroupBox.TabIndex = 1;
            detailsGroupBox.TabStop = false;
            detailsGroupBox.Text = "Détails de la prescription";
            // 
            // medicinesButtonsPanel
            // 
            medicinesButtonsPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            medicinesButtonsPanel.Controls.Add(btnAddMedicine);
            medicinesButtonsPanel.Controls.Add(btnEditMedicine);
            medicinesButtonsPanel.Controls.Add(btnRemoveMedicine);
            medicinesButtonsPanel.Location = new Point(0, 555);
            medicinesButtonsPanel.Name = "medicinesButtonsPanel";
            medicinesButtonsPanel.Size = new Size(360, 40);
            medicinesButtonsPanel.TabIndex = 0;
            // 
            // btnAddMedicine
            // 
            btnAddMedicine.Font = new Font("Segoe UI", 9F);
            btnAddMedicine.Location = new Point(10, 5);
            btnAddMedicine.Name = "btnAddMedicine";
            btnAddMedicine.Size = new Size(100, 30);
            btnAddMedicine.TabIndex = 0;
            btnAddMedicine.Text = "➕ Ajouter";
            btnAddMedicine.Click += BtnAddMedicine_Click;
            // 
            // btnEditMedicine
            // 
            btnEditMedicine.Enabled = false;
            btnEditMedicine.Font = new Font("Segoe UI", 9F);
            btnEditMedicine.Location = new Point(120, 5);
            btnEditMedicine.Name = "btnEditMedicine";
            btnEditMedicine.Size = new Size(100, 30);
            btnEditMedicine.TabIndex = 1;
            btnEditMedicine.Text = "✏ Modifier";
            btnEditMedicine.Click += BtnEditMedicine_Click;
            // 
            // btnRemoveMedicine
            // 
            btnRemoveMedicine.Enabled = false;
            btnRemoveMedicine.Font = new Font("Segoe UI", 9F);
            btnRemoveMedicine.Location = new Point(230, 5);
            btnRemoveMedicine.Name = "btnRemoveMedicine";
            btnRemoveMedicine.Size = new Size(100, 30);
            btnRemoveMedicine.TabIndex = 2;
            btnRemoveMedicine.Text = "❌ Supprimer";
            btnRemoveMedicine.Click += BtnRemoveMedicine_Click;
            // 
            // dgvMedicines
            // 
            dgvMedicines.AllowUserToAddRows = false;
            dgvMedicines.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMedicines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedicines.BackgroundColor = Color.White;
            dgvMedicines.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dgvMedicines.Location = new Point(10, 245);
            dgvMedicines.MultiSelect = false;
            dgvMedicines.Name = "dgvMedicines";
            dgvMedicines.ReadOnly = true;
            dgvMedicines.RowHeadersVisible = false;
            dgvMedicines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicines.Size = new Size(510, 735);
            dgvMedicines.TabIndex = 1;
            dgvMedicines.SelectionChanged += DgvMedicines_SelectionChanged;
            // 
            // lblMedicines
            // 
            lblMedicines.AutoSize = true;
            lblMedicines.Font = new Font("Segoe UI", 9F);
            lblMedicines.Location = new Point(10, 225);
            lblMedicines.Name = "lblMedicines";
            lblMedicines.Size = new Size(85, 15);
            lblMedicines.TabIndex = 2;
            lblMedicines.Text = "Médicaments :";
            // 
            // txtComment
            // 
            txtComment.Font = new Font("Segoe UI", 9F);
            txtComment.Location = new Point(10, 155);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.ScrollBars = ScrollBars.Vertical;
            txtComment.Size = new Size(350, 60);
            txtComment.TabIndex = 3;
            // 
            // lblComment
            // 
            lblComment.AutoSize = true;
            lblComment.Font = new Font("Segoe UI", 9F);
            lblComment.Location = new Point(10, 135);
            lblComment.Name = "lblComment";
            lblComment.Size = new Size(86, 15);
            lblComment.TabIndex = 4;
            lblComment.Text = "Commentaire :";
            // 
            // dtpValidity
            // 
            dtpValidity.Font = new Font("Segoe UI", 9F);
            dtpValidity.Location = new Point(10, 100);
            dtpValidity.Name = "dtpValidity";
            dtpValidity.Size = new Size(350, 23);
            dtpValidity.TabIndex = 5;
            // 
            // lblValidity
            // 
            lblValidity.AutoSize = true;
            lblValidity.Font = new Font("Segoe UI", 9F);
            lblValidity.Location = new Point(10, 80);
            lblValidity.Name = "lblValidity";
            lblValidity.Size = new Size(94, 15);
            lblValidity.TabIndex = 6;
            lblValidity.Text = "Date de validité :";
            // 
            // cmbPatients
            // 
            cmbPatients.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPatients.Font = new Font("Segoe UI", 9F);
            cmbPatients.Location = new Point(10, 45);
            cmbPatients.Name = "cmbPatients";
            cmbPatients.Size = new Size(350, 23);
            cmbPatients.TabIndex = 7;
            // 
            // lblPatient
            // 
            lblPatient.AutoSize = true;
            lblPatient.Font = new Font("Segoe UI", 9F);
            lblPatient.Location = new Point(10, 25);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new Size(50, 15);
            lblPatient.TabIndex = 8;
            lblPatient.Text = "Patient :";
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // PrescriptionsForm
            // 
            ClientSize = new Size(1200, 700);
            Controls.Add(mainPanel);
            Controls.Add(detailsPanel);
            Controls.Add(toolStrip);
            Name = "PrescriptionsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des prescriptions";
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPrescriptions).EndInit();
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            detailsPanel.ResumeLayout(false);
            detailsGroupBox.ResumeLayout(false);
            detailsGroupBox.PerformLayout();
            medicinesButtonsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip;
        private ToolStripButton tsbNew;
        private ToolStripButton tsbSave;
        private ToolStripButton tsbDelete;
        private ToolStripButton tsbExportPdf;
        private ToolStripButton tsbRefresh;
        private Panel mainPanel;
        private Panel searchPanel;
        private Label lblSearch;
        private TextBox txtSearchPatient;
        private DataGridView dgvPrescriptions;
        private Panel detailsPanel;
        private GroupBox detailsGroupBox;
        private Label lblPatient;
        private ComboBox cmbPatients;
        private Label lblValidity;
        private DateTimePicker dtpValidity;
        private Label lblComment;
        private TextBox txtComment;
        private Label lblMedicines;
        private DataGridView dgvMedicines;
        private Panel medicinesButtonsPanel;
        private Button btnAddMedicine;
        private Button btnEditMedicine;
        private Button btnRemoveMedicine;
        private Label lblStatusMessage;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    }
}
