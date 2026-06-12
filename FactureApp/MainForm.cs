using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FactureApp
{
    public class MainForm : Form
    {
        private DataGridView dgvFactures;
        private Button btnAdd, btnEdit, btnDelete;
        private List<Facture> factures = new List<Facture>();
        private int nextId = 1;

        public MainForm()
        {
            Text = "Gestion des Factures";
            Size = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;

            var toolbar = new Panel { Dock = DockStyle.Top, Height = 45, BackColor = Color.FromArgb(52, 73, 94) };
            var titleLabel = new Label { Text = "  📄 Gestion des Factures", ForeColor = Color.White, Font = new Font("Segoe UI", 13, FontStyle.Bold), Dock = DockStyle.Left, Width = 300, TextAlign = ContentAlignment.MiddleLeft };
            toolbar.Controls.Add(titleLabel);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(5), BackColor = Color.FromArgb(236, 240, 241) };

            btnAdd = new Button { Text = "➕ Ajouter", Width = 110, Height = 32, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEdit = new Button { Text = "✏️ Modifier", Width = 110, Height = 32, BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnDelete = new Button { Text = "🗑️ Supprimer", Width = 110, Height = 32, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            btnPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });

            dgvFactures = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(52, 73, 94), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) },
                EnableHeadersVisualStyles = false,
                RowHeadersVisible = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 245, 245) }
            };
            dgvFactures.Columns.Add("Numero", "Numéro");
            dgvFactures.Columns.Add("Date", "Date");
            dgvFactures.Columns.Add("Montant", "Montant");
            dgvFactures.Columns.Add("Devise", "Devise");
            dgvFactures.Columns.Add("Delai", "Délai Paiement");
            dgvFactures.Columns.Add("Moyen", "Moyen Paiement");
            dgvFactures.Columns.Add("Observation", "Observation");

            Controls.Add(dgvFactures);
            Controls.Add(btnPanel);
            Controls.Add(toolbar);
        }

        private void RefreshGrid()
        {
            dgvFactures.Rows.Clear();
            foreach (var f in factures)
                dgvFactures.Rows.Add(f.Numero, f.Date.ToShortDateString(), f.Montant.ToString("N2"), f.Devise, f.DelaiPaiement, f.MoyenPaiement, f.Observation);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var form = new FactureForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                form.Facture.Id = nextId++;
                factures.Add(form.Facture);
                RefreshGrid();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvFactures.CurrentRow == null) return;
            int idx = dgvFactures.CurrentRow.Index;
            var form = new FactureForm(factures[idx]);
            if (form.ShowDialog() == DialogResult.OK) RefreshGrid();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFactures.CurrentRow == null) return;
            if (MessageBox.Show("Supprimer cette facture ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                factures.RemoveAt(dgvFactures.CurrentRow.Index);
                RefreshGrid();
            }
        }
    }
}
