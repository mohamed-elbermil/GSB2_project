using System;
using System.Drawing;
using System.Windows.Forms;

namespace gsbMonolith.Forms
{
    public class BaseForm : Form
    {
        private Action? _saveAction;
        private Action? _deleteAction;

        public void ApplyTheme()
        {
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.WhiteSmoke;
            KeyPreview = true;
        }

        public void ConfigureToolStrip(ToolStrip toolStrip)
        {
            toolStrip.Dock = DockStyle.Top;
            toolStrip.Font = new Font("Segoe UI", 10F);
            toolStrip.RenderMode = ToolStripRenderMode.System;
            toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip.BackColor = Color.FromArgb(245, 245, 245);
            toolStrip.ImageScalingSize = new Size(16, 16);
        }

        public void ConfigureGrid(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
        }

        public void ConfigureRightPanel(Panel panel)
        {
            panel.Dock = DockStyle.Right;
            panel.Padding = new Padding(10);
            panel.BackColor = Color.WhiteSmoke;
        }

        public void BindShortcuts(Action? saveAction, Action? deleteAction)
        {
            _saveAction = saveAction;
            _deleteAction = deleteAction;
            KeyDown += OnKeyDownInternal;
        }

        private void OnKeyDownInternal(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                _saveAction?.Invoke();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Delete)
            {
                _deleteAction?.Invoke();
                e.Handled = true;
            }
        }

        public void ShowStatus(Label label, string message, Color color)
        {
            label.Text = message;
            label.ForeColor = color;
            label.Visible = true;

            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 3000;
            timer.Tick += (s, e) =>
            {
                label.Visible = false;
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }
    }
}

