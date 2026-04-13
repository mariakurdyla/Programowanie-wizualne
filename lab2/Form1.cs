using System;
using System.Windows.Forms;

namespace lab2
{
    public partial class Form1 : Form
    {
        private decimal kosztKomputera = 0m;
        private decimal kosztMonitora = 0m;

        public Form1()
        {
            InitializeComponent();
            AktualizujPodsumowanie();
        }

        private void AktualizujPodsumowanie()
        {
            decimal suma = kosztKomputera + kosztMonitora;
            lblCenaSuma.Text = $"Suma: {suma} zł";
        }

        private void btnKomputer_Click(object sender, EventArgs e)
        {
            FormKomputer formKomputer = new FormKomputer();
            if (formKomputer.ShowDialog() == DialogResult.OK)
            {
                kosztKomputera = formKomputer.KosztZestawu;
                lblPodsumowanieKomp.Text = $"Komputer: {formKomputer.OpisZestawu}";
                AktualizujPodsumowanie();
            }
        }

        private void btnMonitor_Click(object sender, EventArgs e)
        {
            FormMonitor formMonitor = new FormMonitor();
            if (formMonitor.ShowDialog() == DialogResult.OK)
            {
                var daneMonitora = formMonitor.PobierzWybranyMonitor();
                kosztMonitora = daneMonitora.Cena;
                lblPodsumowanieMonitor.Text = $"Monitor: {daneMonitora.Nazwa}";
                AktualizujPodsumowanie();
            }
        }
    }
}