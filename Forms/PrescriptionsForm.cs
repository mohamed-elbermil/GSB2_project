using gsbMonolith.DAO;
using gsbMonolith.Models;
using gsbMonolith.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace gsbMonolith.Forms
{
    /// <summary>
    /// Form used to display, create, edit, delete, and export prescriptions.
    /// Professional interface with ToolStrip, central list, and side details panel.
    /// </summary>
    public partial class PrescriptionsForm : BaseForm
    {
        private readonly PrescriptionDAO prescriptionDAO = new PrescriptionDAO();
        private readonly PatientDAO patientDAO = new PatientDAO();
        private readonly MedicineDAO medicineDAO = new MedicineDAO();
        private readonly UserDAO userDAO = new UserDAO();
        private readonly User currentUser;

        /// <summary>
        /// If set, indicates that the user is currently editing an existing prescription.
        /// If null → a new prescription will be created.
        /// </summary>
        private int? editingPrescriptionId = null;

        /// <summary>
        /// List of medicines available for selection
        /// </summary>
        private List<Medicine> allMedicines = new List<Medicine>();

        /// <summary>
        /// List of selected medicines for the current prescription
        /// </summary>
        private List<(int Id_medicine, int Quantity, string Dosage)> selectedMedicines = new List<(int, int, string)>();

        /// <summary>
        /// Initializes the form and loads patients, medicines and existing prescriptions.
        /// </summary>
        /// <param name="user">Connected user creating/editing the prescriptions.</param>
        public PrescriptionsForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            ApplyTheme();
            ConfigureToolStrip(toolStrip);
            ConfigureGrid(dgvPrescriptions);
            ConfigureRightPanel(detailsPanel);
            BindShortcuts(() => BtnSave_Click(null, null), () => BtnDelete_Click(null, null));
            LoadPatients();
            LoadAllMedicines();
            LoadPrescriptions();
            UpdateButtonStates();
        }

        /// <summary>
        /// Loads the list of patients and fills the ComboBox with their names.
        /// </summary>
        private void LoadPatients()
        {
            try
            {
                var patients = patientDAO.GetPatientsForComboBox();

                cmbPatients.DataSource = patients
                    .Select(p => new { Id = p.Id_patient, FullName = $"{p.Name} {p.Firstname}" })
                    .ToList();

                cmbPatients.DisplayMember = "FullName";
                cmbPatients.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des patients : " + ex.Message);
            }
        }

        /// <summary>
        /// Loads all medicines from the database.
        /// </summary>
        private void LoadAllMedicines()
        {
            try
            {
                allMedicines = medicineDAO.GetAllMedicines();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des médicaments : " + ex.Message);
            }
        }

        /// <summary>
        /// Loads all existing prescriptions into the prescriptions DataGridView.
        /// </summary>
        private void LoadPrescriptions()
        {
            try
            {
                var prescriptions = prescriptionDAO.GetAllPrescriptions();
                dgvPrescriptions.DataSource = prescriptions;

                // Configure columns
                if (dgvPrescriptions.Columns["Id"] != null)
                    dgvPrescriptions.Columns["Id"].Visible = false;

                if (dgvPrescriptions.Columns["IsExpired"] != null)
                    dgvPrescriptions.Columns["IsExpired"].Visible = false;

                // Set column headers
                if (dgvPrescriptions.Columns["Patient"] != null)
                    dgvPrescriptions.Columns["Patient"].HeaderText = "Patient";
                if (dgvPrescriptions.Columns["DateCréation"] != null)
                    dgvPrescriptions.Columns["DateCréation"].HeaderText = "Date de création";
                if (dgvPrescriptions.Columns["DateValidité"] != null)
                    dgvPrescriptions.Columns["DateValidité"].HeaderText = "Date de validité";
                if (dgvPrescriptions.Columns["NombreMédicaments"] != null)
                    dgvPrescriptions.Columns["NombreMédicaments"].HeaderText = "Nombre de médicaments";
                if (dgvPrescriptions.Columns["Statut"] != null)
                    dgvPrescriptions.Columns["Statut"].HeaderText = "Statut";

                // Apply color coding based on status
                dgvPrescriptions.CellFormatting += DgvPrescriptions_CellFormatting;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des prescriptions : " + ex.Message);
            }
        }

        /// <summary>
        /// Applies color coding to rows based on prescription status.
        /// </summary>
        private void DgvPrescriptions_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvPrescriptions.Rows[e.RowIndex];
            var isExpired = false;

            if (row.DataBoundItem != null)
            {
                var item = row.DataBoundItem;
                var isExpiredProperty = item.GetType().GetProperty("IsExpired");
                if (isExpiredProperty != null)
                {
                    isExpired = (bool)(isExpiredProperty.GetValue(item) ?? false);
                }
            }

            if (isExpired)
            {
                row.DefaultCellStyle.BackColor = Color.LightCoral;
                row.DefaultCellStyle.ForeColor = Color.DarkRed;
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.LightGreen;
                row.DefaultCellStyle.ForeColor = Color.DarkGreen;
            }
        }

        /// <summary>
        /// Refresh button handler. Reloads prescriptions from the database.
        /// </summary>
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadPrescriptions();
            ShowStatusMessage("Liste rafraîchie", Color.Blue);
        }

        /// <summary>
        /// New prescription button handler. Resets fields and enables edit mode.
        /// </summary>
        private void BtnNew_Click(object sender, EventArgs e)
        {
            editingPrescriptionId = null;
            ClearFields();
            detailsPanel.Enabled = true;
            UpdateButtonStates();
            ShowStatusMessage("Nouvelle prescription", Color.Blue);
        }

        /// <summary>
        /// When a prescription row is clicked, loads its details for editing.
        /// </summary>
        private void DgvPrescriptions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadPrescriptionDetails(e.RowIndex);
        }

        /// <summary>
        /// Double-click handler for editing a prescription.
        /// </summary>
        private void DgvPrescriptions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadPrescriptionDetails(e.RowIndex);
        }

        /// <summary>
        /// Selection changed handler to update button states.
        /// </summary>
        private void DgvPrescriptions_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        /// <summary>
        /// Loads prescription details into the side panel.
        /// </summary>
        private void LoadPrescriptionDetails(int rowIndex)
        {
            var row = dgvPrescriptions.Rows[rowIndex];
            if (row.DataBoundItem == null) return;

            var item = row.DataBoundItem;
            var idProperty = item.GetType().GetProperty("Id");
            if (idProperty == null) return;

            editingPrescriptionId = (int)idProperty.GetValue(item);

            var presc = prescriptionDAO.GetPrescriptionById(editingPrescriptionId.Value);
            if (presc == null) return;

            // Fill patient + date
            cmbPatients.SelectedValue = presc.Id_patient;
            dtpValidity.Value = DateTime.Parse(presc.Date);

            // Load medicines
            var medList = prescriptionDAO.GetMedicinesWithQuantities(editingPrescriptionId.Value);
            selectedMedicines.Clear();
            dgvMedicines.Rows.Clear();

            foreach (var medTuple in medList)
            {
                var medicine = medicineDAO.GetById(medTuple.Id_medicine);
                if (medicine != null)
                {
                    selectedMedicines.Add((medTuple.Id_medicine, medTuple.Quantity, medicine.Dosage));
                    dgvMedicines.Rows.Add(
                        medicine.Name,
                        $"{medicine.Dosage}mg",
                        $"{medTuple.Quantity} jours",
                        medTuple.Id_medicine,
                        medTuple.Quantity
                    );
                }
            }

            detailsPanel.Enabled = true;
            UpdateButtonStates();
        }

        /// <summary>
        /// Saves a prescription: validates and creates or updates.
        /// </summary>
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbPatients.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un patient.");
                return;
            }

            if (selectedMedicines.Count == 0)
            {
                MessageBox.Show("Veuillez ajouter au moins un médicament.");
                return;
            }

            int idPatient = (int)cmbPatients.SelectedValue;
            string date = dtpValidity.Value.ToString("yyyy-MM-dd");

            // Convert selected medicines to the format expected by DAO
            var medicinesForDAO = selectedMedicines.Select(m => (m.Id_medicine, m.Quantity)).ToList();

            bool success;

            // Update or creation logic
            if (editingPrescriptionId.HasValue)
                success = prescriptionDAO.UpdatePrescription(editingPrescriptionId.Value, date, medicinesForDAO);
            else
                success = prescriptionDAO.CreatePrescriptionWithMedicines(
                    new Prescription(0, currentUser.Id, idPatient, date),
                    medicinesForDAO
                );

            if (success)
            {
                ShowStatusMessage("✅ Prescription enregistrée avec succès !", Color.Green);
                LoadPrescriptions();
                ClearFields();
                editingPrescriptionId = null;
                detailsPanel.Enabled = false;
                UpdateButtonStates();
            }
            else
            {
                MessageBox.Show("❌ Erreur lors de l'enregistrement.");
            }
        }

        /// <summary>
        /// Deletes the selected prescription after confirmation.
        /// </summary>
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPrescriptions.SelectedRows.Count == 0) return;

            var row = dgvPrescriptions.SelectedRows[0];
            if (row.DataBoundItem == null) return;

            var item = row.DataBoundItem;
            var idProperty = item.GetType().GetProperty("Id");
            if (idProperty == null) return;

            int idPresc = (int)idProperty.GetValue(item);

            if (MessageBox.Show("Confirmer la suppression ?", "Supprimer", MessageBoxButtons.YesNo)
                == DialogResult.Yes)
            {
                if (prescriptionDAO.DeletePrescription(idPresc))
                {
                    LoadPrescriptions();
                    ClearFields();
                    detailsPanel.Enabled = false;
                    UpdateButtonStates();
                    ShowStatusMessage("Prescription supprimée", Color.Blue);
                }
                else
                {
                    MessageBox.Show("❌ Erreur lors de la suppression.");
                }
            }
        }

        /// <summary>
        /// Exports a selected prescription to PDF.
        /// </summary>
        private void BtnExportPdf_Click(object sender, EventArgs e)
        {
            if (dgvPrescriptions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une prescription.");
                return;
            }

            var row = dgvPrescriptions.SelectedRows[0];
            if (row.DataBoundItem == null) return;

            var item = row.DataBoundItem;
            var idProperty = item.GetType().GetProperty("Id");
            if (idProperty == null) return;

            int idPresc = (int)idProperty.GetValue(item);

            var presc = prescriptionDAO.GetPrescriptionById(idPresc);
            var patient = patientDAO.GetPatientById(presc.Id_patient);

            var meds = prescriptionDAO.GetMedicinesWithQuantities(idPresc)
                                      .Select(m => (medicineDAO.GetById(m.Id_medicine), m.Quantity))
                                      .ToList();

            var doctor = userDAO.GetUserById(presc.Id_user);

            PdfExporter.ExportPrescription(presc, patient, doctor, meds);
        }

        /// <summary>
        /// Adds a new medicine to the prescription.
        /// </summary>
        private void BtnAddMedicine_Click(object sender, EventArgs e)
        {
            using (var form = new MedicineSelectionForm(allMedicines))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var selectedMedicine = form.SelectedMedicine;
                    var quantity = form.Quantity;
                    var dosage = form.Dosage;

                    if (selectedMedicine != null && quantity > 0)
                    {
                        // Check if medicine already exists
                        var existing = selectedMedicines.FirstOrDefault(m => m.Id_medicine == selectedMedicine.Id_medicine);
                        if (existing.Id_medicine != 0)
                        {
                            MessageBox.Show("Ce médicament est déjà dans la liste.");
                            return;
                        }

                        selectedMedicines.Add((selectedMedicine.Id_medicine, quantity, dosage));
                        dgvMedicines.Rows.Add(
                            selectedMedicine.Name,
                            $"{dosage}mg",
                            $"{quantity} jours",
                            selectedMedicine.Id_medicine,
                            quantity
                        );
                        UpdateMedicineButtons();
                    }
                }
            }
        }

        /// <summary>
        /// Edits the selected medicine in the prescription.
        /// </summary>
        private void BtnEditMedicine_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count == 0) return;

            var row = dgvMedicines.SelectedRows[0];
            var medicineId = Convert.ToInt32(row.Cells["colMedicineId"].Value);
            var currentQuantity = Convert.ToInt32(row.Cells["colQuantity"].Value);
            var currentDosage = row.Cells["colDosage"].Value?.ToString()?.Replace("mg", "") ?? "";

            var medicine = allMedicines.FirstOrDefault(m => m.Id_medicine == medicineId);
            if (medicine == null) return;

            using (var form = new MedicineSelectionForm(allMedicines, medicine, currentQuantity, currentDosage))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var quantity = form.Quantity;
                    var dosage = form.Dosage;

                    // Update the list
                    var index = selectedMedicines.FindIndex(m => m.Id_medicine == medicineId);
                    if (index >= 0)
                    {
                        selectedMedicines[index] = (medicineId, quantity, dosage);
                    }

                    // Update the grid
                    row.Cells["colDosage"].Value = $"{dosage}mg";
                    row.Cells["colDuration"].Value = $"{quantity} jours";
                    row.Cells["colQuantity"].Value = quantity;
                }
            }
        }

        /// <summary>
        /// Removes the selected medicine from the prescription.
        /// </summary>
        private void BtnRemoveMedicine_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.SelectedRows.Count == 0) return;

            var row = dgvMedicines.SelectedRows[0];
            var medicineId = Convert.ToInt32(row.Cells["colMedicineId"].Value);

            selectedMedicines.RemoveAll(m => m.Id_medicine == medicineId);
            dgvMedicines.Rows.Remove(row);
            UpdateMedicineButtons();
        }

        /// <summary>
        /// Updates the state of medicine action buttons.
        /// </summary>
        private void DgvMedicines_SelectionChanged(object sender, EventArgs e)
        {
            UpdateMedicineButtons();
        }

        /// <summary>
        /// Updates medicine buttons enabled state.
        /// </summary>
        private void UpdateMedicineButtons()
        {
            bool hasSelection = dgvMedicines.SelectedRows.Count > 0;
            btnEditMedicine.Enabled = hasSelection;
            btnRemoveMedicine.Enabled = hasSelection;
        }

        /// <summary>
        /// Updates button states based on current context.
        /// </summary>
        private void UpdateButtonStates()
        {
            bool hasSelection = dgvPrescriptions.SelectedRows.Count > 0;
            bool isEditing = editingPrescriptionId.HasValue || detailsPanel.Enabled;

            tsbSave.Enabled = isEditing;
            tsbDelete.Enabled = hasSelection;
            tsbExportPdf.Enabled = hasSelection;
        }

        /// <summary>
        /// Filters prescriptions by patient name.
        /// </summary>
        private void TxtSearchPatient_TextChanged(object sender, EventArgs e)
        {
            if (dgvPrescriptions.DataSource == null) return;

            var allPrescriptions = prescriptionDAO.GetAllPrescriptions();
            var searchText = txtSearchPatient.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgvPrescriptions.DataSource = allPrescriptions;
            }
            else
            {
                var filtered = allPrescriptions
                    .Where(p =>
                    {
                        var patientProperty = p.GetType().GetProperty("Patient");
                        if (patientProperty == null) return false;
                        var patientValue = patientProperty.GetValue(p)?.ToString() ?? "";
                        return patientValue.ToLower().Contains(searchText);
                    })
                    .ToList();
                dgvPrescriptions.DataSource = filtered;
            }
        }

        /// <summary>
        /// Resets input fields and clears selections.
        /// </summary>
        private void ClearFields()
        {
            dtpValidity.Value = DateTime.Now;
            txtComment.Clear();
            selectedMedicines.Clear();
            dgvMedicines.Rows.Clear();
            if (cmbPatients.Items.Count > 0)
                cmbPatients.SelectedIndex = 0;
        }

        /// <summary>
        /// Shows a status message at the bottom of the details panel.
        /// </summary>
        private void ShowStatusMessage(string message, Color color)
        {
            lblStatusMessage.Text = message;
            lblStatusMessage.ForeColor = color;
            lblStatusMessage.Visible = true;

            // Hide after 3 seconds
            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 3000;
            timer.Tick += (s, e) =>
            {
                lblStatusMessage.Visible = false;
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }
    }

    /// <summary>
    /// Simple form for selecting a medicine and entering quantity/dosage.
    /// </summary>
    public class MedicineSelectionForm : Form
    {
        private ComboBox cmbMedicine;
        private NumericUpDown numQuantity;
        private TextBox txtDosage;
        private Button btnOK;
        private Button btnCancel;
        private List<Medicine> medicines;

        public Medicine? SelectedMedicine { get; private set; }
        public int Quantity { get; private set; }
        public string Dosage { get; private set; }

        public MedicineSelectionForm(List<Medicine> medicines, Medicine? preSelected = null, int preQuantity = 1, string preDosage = "")
        {
            this.medicines = medicines;
            InitializeComponent();

            cmbMedicine.DataSource = medicines;
            cmbMedicine.DisplayMember = "Name";
            cmbMedicine.ValueMember = "Id_medicine";

            if (preSelected != null)
            {
                cmbMedicine.SelectedValue = preSelected.Id_medicine;
                numQuantity.Value = preQuantity;
                txtDosage.Text = preDosage;
            }
            else if (medicines.Count > 0)
            {
                cmbMedicine.SelectedIndex = 0;
                var firstMed = medicines[0];
                txtDosage.Text = firstMed.Dosage;
            }
        }

        private void InitializeComponent()
        {
            cmbMedicine = new ComboBox();
            numQuantity = new NumericUpDown();
            txtDosage = new TextBox();
            btnOK = new Button();
            btnCancel = new Button();

            SuspendLayout();

            // Form
            Text = "Ajouter un médicament";
            Size = new Size(400, 200);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            // Medicine ComboBox
            cmbMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedicine.Location = new Point(20, 20);
            cmbMedicine.Size = new Size(350, 23);
            cmbMedicine.SelectedIndexChanged += CmbMedicine_SelectedIndexChanged;

            // Quantity
            var lblQuantity = new Label();
            lblQuantity.Text = "Durée (jours) :";
            lblQuantity.Location = new Point(20, 60);
            lblQuantity.Size = new Size(120, 23);
            numQuantity.Location = new Point(150, 60);
            numQuantity.Size = new Size(100, 23);
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 365;
            numQuantity.Value = 1;

            // Dosage
            var lblDosage = new Label();
            lblDosage.Text = "Posologie (mg) :";
            lblDosage.Location = new Point(20, 90);
            lblDosage.Size = new Size(120, 23);
            txtDosage.Location = new Point(150, 90);
            txtDosage.Size = new Size(100, 23);

            // Buttons
            btnOK.Text = "OK";
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Location = new Point(200, 130);
            btnOK.Size = new Size(75, 30);
            btnOK.Click += BtnOK_Click;

            btnCancel.Text = "Annuler";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(285, 130);
            btnCancel.Size = new Size(75, 30);

            Controls.AddRange(new Control[] {
                new Label { Text = "Médicament :", Location = new Point(20, 0), Size = new Size(120, 20) },
                cmbMedicine,
                lblQuantity,
                numQuantity,
                lblDosage,
                txtDosage,
                btnOK,
                btnCancel
            });

            ResumeLayout(false);
        }

        private void CmbMedicine_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMedicine.SelectedItem is Medicine med)
            {
                txtDosage.Text = med.Dosage;
            }
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (cmbMedicine.SelectedItem is Medicine med)
            {
                SelectedMedicine = med;
                Quantity = (int)numQuantity.Value;
                Dosage = string.IsNullOrWhiteSpace(txtDosage.Text) ? med.Dosage : txtDosage.Text;
            }
        }
    }
}
