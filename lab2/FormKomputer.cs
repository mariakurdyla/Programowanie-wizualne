using System;
using System.Windows.Forms;

namespace lab2
{
    public partial class FormKomputer : Form
    {
        public decimal KosztZestawu { get; private set; }
        public string OpisZestawu { get; private set; }

        public FormKomputer()
        {
            InitializeComponent();
            cmbProcesor.SelectedIndex = 0;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            decimal cenaProcesora = cmbProcesor.SelectedIndex == 0 ? 800m : 1200m;
            decimal cenaDysku = 0m;
            string nazwaDysku = "";

            if (radDysk240.Checked) { cenaDysku = 150m; nazwaDysku = "240 GB SSD"; }
            else if (radDysk500.Checked) { cenaDysku = 200m; nazwaDysku = "500 GB SATA"; }
            else if (radDysk1000.Checked) { cenaDysku = 350m; nazwaDysku = "1000 GB SATA"; }

            KosztZestawu = cenaProcesora + cenaDysku;
            OpisZestawu = $"{cmbProcesor.SelectedItem} + {nazwaDysku}";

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