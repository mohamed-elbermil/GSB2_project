using System.Drawing;
using System.Windows.Forms;

namespace gsbMonolith.Forms
{
    partial class MedicinesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvMedicines = new DataGridView();
            groupBoxAdd = new GroupBox();
            txtDosage = new TextBox();
            txtName = new TextBox();
            txtDescription = new TextBox();
            txtMolecule = new TextBox();
            labelDosage = new Label();
            labelName = new Label();
            labelDescription = new Label();
            labelMolecule = new Label();
            BtnSave = new Button();
            toolStrip = new ToolStrip();
            tsbNew = new ToolStripButton();
            tsbSave = new ToolStripButton();
            tsbDelete = new ToolStripButton();
            tsbRefresh = new ToolStripButton();
            mainPanel = new Panel();
            detailsPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).BeginInit();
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
            // dgvMedicines
            // 
            dgvMedicines.AllowUserToAddRows = false;
            dgvMedicines.AllowUserToDeleteRows = false;
            dgvMedicines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedicines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicines.Dock = DockStyle.Fill;
            dgvMedicines.Name = "dgvMedicines";
            dgvMedicines.ReadOnly = true;
            dgvMedicines.RowTemplate.Height = 25;
            dgvMedicines.TabIndex = 1;
            dgvMedicines.SelectionChanged += DgvMedicines_SelectionChanged;
            // 
            // mainPanel
            // 
            mainPanel.Controls.Add(dgvMedicines);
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
            groupBoxAdd.Dock = DockStyle.Fill;
            groupBoxAdd.Location = new Point(10, 10);
            groupBoxAdd.Name = "groupBoxAdd";
            groupBoxAdd.Padding = new Padding(10);
            groupBoxAdd.Size = new Size(360, 655);
            groupBoxAdd.TabIndex = 5;
            groupBoxAdd.TabStop = false;
            groupBoxAdd.Text = "Détails du médicament";
            // 
            // groupBoxAdd
            // 
            groupBoxAdd.Controls.Add(txtDosage);
            groupBoxAdd.Controls.Add(txtName);
            groupBoxAdd.Controls.Add(txtDescription);
            groupBoxAdd.Controls.Add(txtMolecule);
            groupBoxAdd.Controls.Add(labelDosage);
            groupBoxAdd.Controls.Add(labelName);
            groupBoxAdd.Controls.Add(labelDescription);
            groupBoxAdd.Controls.Add(labelMolecule);
            groupBoxAdd.Controls.Add(BtnSave);
            groupBoxAdd.Visible = false;
            // 
            // txtDosage
            // 
            txtDosage.BorderStyle = BorderStyle.FixedSingle;
            txtDosage.Location = new Point(117, 88);
            txtDosage.Name = "txtDosage";
            txtDosage.Size = new Size(150, 25);
            txtDosage.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Location = new Point(117, 48);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 25);
            txtName.TabIndex = 1;
            // 
            // txtDescription
            // 
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Location = new Point(117, 170);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(467, 25);
            txtDescription.TabIndex = 2;
            // 
            // txtMolecule
            // 
            txtMolecule.BorderStyle = BorderStyle.FixedSingle;
            txtMolecule.Location = new Point(117, 128);
            txtMolecule.Name = "txtMolecule";
            txtMolecule.Size = new Size(150, 25);
            txtMolecule.TabIndex = 3;
            // 
            // labelDosage
            // 
            labelDosage.AutoSize = true;
            labelDosage.Location = new Point(17, 91);
            labelDosage.Name = "labelDosage";
            labelDosage.Size = new Size(60, 17);
            labelDosage.TabIndex = 4;
            labelDosage.Text = "Dosage :";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(17, 50);
            labelName.Name = "labelName";
            labelName.Size = new Size(44, 17);
            labelName.TabIndex = 5;
            labelName.Text = "Nom :";
            // 
            // labelDescription
            // 
            labelDescription.AutoSize = true;
            labelDescription.Location = new Point(17, 174);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(81, 17);
            labelDescription.TabIndex = 6;
            labelDescription.Text = "Description :";
            // 
            // labelMolecule
            // 
            labelMolecule.AutoSize = true;
            labelMolecule.Location = new Point(17, 131);
            labelMolecule.Name = "labelMolecule";
            labelMolecule.Size = new Size(68, 17);
            labelMolecule.TabIndex = 7;
            labelMolecule.Text = "Molécule :";
            // 
            // BtnSave
            // 
            BtnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BtnSave.Location = new Point(17, 218);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(110, 34);
            BtnSave.TabIndex = 8;
            BtnSave.Text = "💾 Enregistrer";
            BtnSave.UseVisualStyleBackColor = true;
            BtnSave.Click += BtnSave_Click;
            // 
            
            // 
            // MedicinesForm
            // 
            ClientSize = new Size(1200, 700);
            Controls.Add(mainPanel);
            Controls.Add(detailsPanel);
            Controls.Add(toolStrip);
            Name = "MedicinesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des médicaments";
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            mainPanel.ResumeLayout(false);
            detailsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).EndInit();
            groupBoxAdd.ResumeLayout(false);
            groupBoxAdd.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ToolStrip toolStrip;
        private ToolStripButton tsbNew;
        private ToolStripButton tsbSave;
        private ToolStripButton tsbDelete;
        private ToolStripButton tsbRefresh;
        private Panel mainPanel;
        private DataGridView dgvMedicines;
        private Panel detailsPanel;
        private GroupBox groupBoxAdd;
        private TextBox txtDosage;
        private TextBox txtName;
        private TextBox txtDescription;
        private TextBox txtMolecule;
        private Label labelDosage;
        private Label labelName;
        private Label labelDescription;
        private Label labelMolecule;
        private Button BtnSave;
    }
}
