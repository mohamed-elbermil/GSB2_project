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
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            groupBoxAdd.SuspendLayout();
            SuspendLayout();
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
            dgvPatients.Location = new Point(20, 79);
            dgvPatients.Name = "dgvPatients";
            dgvPatients.ReadOnly = true;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.Size = new Size(740, 283);
            dgvPatients.TabIndex = 4;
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
            groupBoxAdd.Location = new Point(20, 385);
            groupBoxAdd.Name = "groupBoxAdd";
            groupBoxAdd.Size = new Size(740, 170);
            groupBoxAdd.TabIndex = 0;
            groupBoxAdd.TabStop = false;
            groupBoxAdd.Text = "Ajouter un patient";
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
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(800, 589);
            Controls.Add(groupBoxAdd);
            Controls.Add(BtnAdd);
            Controls.Add(BtnRefresh);
            Controls.Add(BtnDelete);
            Controls.Add(dgvPatients);
            Controls.Add(Title_label);
            Name = "PatientsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des patients";
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            groupBoxAdd.ResumeLayout(false);
            groupBoxAdd.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
