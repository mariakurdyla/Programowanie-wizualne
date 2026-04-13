using System;
using System.Windows.Forms;

namespace lab2
{
    public partial class FormMonitor : Form
    {
        private string wybranaNazwa = "";
        private decimal wybranaCena = 0m;

        public FormMonitor()
        {
            InitializeComponent();
            InicjalizujListe();
        }

        private void InicjalizujListe()
        {
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.Columns.Add("Model", 120);
            listView1.Columns.Add("Cena", 60);

            listView1.Items.Add(new ListViewItem(new[] { "Monitor 24 cale", "500" }));
            listView1.Items.Add(new ListViewItem(new[] { "Monitor 27 cali", "800" }));
            listView1.Items.Add(new ListViewItem(new[] { "Monitor Ultrawide", "1500" }));
        }

        public (string Nazwa, decimal Cena) PobierzWybranyMonitor()
        {
            return (wybranaNazwa, wybranaCena);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                wybranaNazwa = listView1.SelectedItems[0].SubItems[0].Text;
                wybranaCena = decimal.Parse(listView1.SelectedItems[0].SubItems[1].Text);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Wybierz monitor z listy!");
            }
        }

        private void btnAnuluj_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}