using System;
using System.Windows.Forms;

namespace lab3
{
    public partial class FormDodaj : Form
    {
        public int PracownikId { get; private set; }
        public string Imie { get; private set; }
        public string Nazwisko { get; private set; }
        public int Wiek { get; private set; }
        public string Stanowisko { get; private set; }

        public FormDodaj(int nadaneId)
        {
            InitializeComponent();
            PracownikId = nadaneId;

            cmbStanowisko.Items.AddRange(new string[] { "Programista", "Kierownik", "Księgowy" });
            cmbStanowisko.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cmbStanowisko.Items.Count > 0)
                cmbStanowisko.SelectedIndex = 0;
        }

        private void btnZatwierdz_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtImie.Text) || string.IsNullOrWhiteSpace(txtNazwisko.Text))
            {
                MessageBox.Show("Uzupełnij dane", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Imie = txtImie.Text;
            Nazwisko = txtNazwisko.Text;
            Wiek = (int)numWiek.Value;
            Stanowisko = cmbStanowisko.SelectedItem.ToString();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnAnuluj_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}