using System;
using System.Windows.Forms;

namespace FactureApp
{
    public class FactureForm : Form
    {
        public Facture Facture { get; private set; }

        private TextBox txtNumero, txtMontant, txtDevise, txtDelai, txtMoyen, txtObservation;
        private DateTimePicker dtpDate;
        private Button btnSave, btnCancel;

        public FactureForm(Facture facture = null)
        {
            Text = facture == null ? "Nouvelle Facture" : "Modifier Facture";
            Size = new System.Drawing.Size(420, 380);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 9, Padding = new Padding(10) };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

            string[] labels = { "Numéro:", "Date:", "Montant:", "Devise:", "Délai de paiement:", "Moyen de paiement:", "Observation:" };
            for (int i = 0; i < labels.Length; i++)
                panel.Controls.Add(new Label { Text = labels[i], Anchor = AnchorStyles.Left | AnchorStyles.Right, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, i);

            txtNumero = new TextBox { Dock = DockStyle.Fill };
            dtpDate = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short };
            txtMontant = new TextBox { Dock = DockStyle.Fill };
            txtDevise = new TextBox { Dock = DockStyle.Fill };
            txtDelai = new TextBox { Dock = DockStyle.Fill };
            txtMoyen = new TextBox { Dock = DockStyle.Fill };
            txtObservation = new TextBox { Dock = DockStyle.Fill, Multiline = true, Height = 50 };

            panel.Controls.Add(txtNumero, 1, 0);
            panel.Controls.Add(dtpDate, 1, 1);
            panel.Controls.Add(txtMontant, 1, 2);
            panel.Controls.Add(txtDevise, 1, 3);
            panel.Controls.Add(txtDelai, 1, 4);
            panel.Controls.Add(txtMoyen, 1, 5);
            panel.Controls.Add(txtObservation, 1, 6);

            btnSave = new Button { Text = "Enregistrer", DialogResult = DialogResult.OK, Width = 100 };
            btnCancel = new Button { Text = "Annuler", DialogResult = DialogResult.Cancel, Width = 100 };
            btnSave.Click += BtnSave_Click;

            var btnPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
            btnPanel.Controls.Add(btnCancel);
            btnPanel.Controls.Add(btnSave);
            panel.Controls.Add(btnPanel, 1, 7);

            Controls.Add(panel);
            AcceptButton = btnSave;
            CancelButton = btnCancel;

            if (facture != null)
            {
                txtNumero.Text = facture.Numero;
                dtpDate.Value = facture.Date;
                txtMontant.Text = facture.Montant.ToString();
                txtDevise.Text = facture.Devise;
                txtDelai.Text = facture.DelaiPaiement;
                txtMoyen.Text = facture.MoyenPaiement;
                txtObservation.Text = facture.Observation;
                Facture = facture;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumero.Text)) { MessageBox.Show("Le numéro est requis."); return; }
            if (!decimal.TryParse(txtMontant.Text, out decimal montant)) { MessageBox.Show("Montant invalide."); return; }

            Facture = Facture ?? new Facture();
            Facture.Numero = txtNumero.Text;
            Facture.Date = dtpDate.Value;
            Facture.Montant = montant;
            Facture.Devise = txtDevise.Text;
            Facture.DelaiPaiement = txtDelai.Text;
            Facture.MoyenPaiement = txtMoyen.Text;
            Facture.Observation = txtObservation.Text;
        }
    }
}
