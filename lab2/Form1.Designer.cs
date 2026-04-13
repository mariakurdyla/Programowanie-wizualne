namespace lab2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnKomputer = new System.Windows.Forms.Button();
            this.btnMonitor = new System.Windows.Forms.Button();
            this.lblPodsumowanieKomp = new System.Windows.Forms.Label();
            this.lblPodsumowanieMonitor = new System.Windows.Forms.Label();
            this.lblCenaSuma = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // btnKomputer
            this.btnKomputer.Location = new System.Drawing.Point(30, 30);
            this.btnKomputer.Size = new System.Drawing.Size(120, 40);
            this.btnKomputer.Text = "Wybierz Komputer";
            this.btnKomputer.Click += new System.EventHandler(this.btnKomputer_Click);
            // btnMonitor
            this.btnMonitor.Location = new System.Drawing.Point(170, 30);
            this.btnMonitor.Size = new System.Drawing.Size(120, 40);
            this.btnMonitor.Text = "Wybierz Monitor";
            this.btnMonitor.Click += new System.EventHandler(this.btnMonitor_Click);
            // lblPodsumowanieKomp
            this.lblPodsumowanieKomp.Location = new System.Drawing.Point(30, 90);
            this.lblPodsumowanieKomp.Size = new System.Drawing.Size(260, 40);
            this.lblPodsumowanieKomp.Text = "Komputer: Brak";
            // lblPodsumowanieMonitor
            this.lblPodsumowanieMonitor.Location = new System.Drawing.Point(30, 140);
            this.lblPodsumowanieMonitor.Size = new System.Drawing.Size(260, 40);
            this.lblPodsumowanieMonitor.Text = "Monitor: Brak";
            // lblCenaSuma
            this.lblCenaSuma.Location = new System.Drawing.Point(30, 190);
            this.lblCenaSuma.Size = new System.Drawing.Size(260, 20);
            this.lblCenaSuma.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            this.lblCenaSuma.Text = "Suma: 0 zł";
            // Form1
            this.ClientSize = new System.Drawing.Size(320, 230);
            this.Controls.Add(this.lblCenaSuma);
            this.Controls.Add(this.lblPodsumowanieMonitor);
            this.Controls.Add(this.lblPodsumowanieKomp);
            this.Controls.Add(this.btnMonitor);
            this.Controls.Add(this.btnKomputer);
            this.Name = "Form1";
            this.Text = "Kalkulator Zestawów";
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.Button btnKomputer;
        private System.Windows.Forms.Button btnMonitor;
        private System.Windows.Forms.Label lblPodsumowanieKomp;
        private System.Windows.Forms.Label lblPodsumowanieMonitor;
        private System.Windows.Forms.Label lblCenaSuma;
    }
}