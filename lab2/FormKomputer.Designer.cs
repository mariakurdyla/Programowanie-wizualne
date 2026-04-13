namespace lab2
{
    partial class FormKomputer
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbProcesor = new System.Windows.Forms.ComboBox();
            this.lblProcesor = new System.Windows.Forms.Label();
            this.groupBoxDysk = new System.Windows.Forms.GroupBox();
            this.radDysk1000 = new System.Windows.Forms.RadioButton();
            this.radDysk500 = new System.Windows.Forms.RadioButton();
            this.radDysk240 = new System.Windows.Forms.RadioButton();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnAnuluj = new System.Windows.Forms.Button();
            this.groupBoxDysk.SuspendLayout();
            this.SuspendLayout();
            // lblProcesor
            this.lblProcesor.Location = new System.Drawing.Point(20, 20);
            this.lblProcesor.Size = new System.Drawing.Size(100, 20);
            this.lblProcesor.Text = "Wybierz procesor:";
            // cmbProcesor
            this.cmbProcesor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProcesor.Items.AddRange(new object[] { "Intel Core i5 (800 zł)", "Intel Core i7 (1200 zł)" });
            this.cmbProcesor.Location = new System.Drawing.Point(20, 45);
            this.cmbProcesor.Size = new System.Drawing.Size(200, 21);
            // groupBoxDysk
            this.groupBoxDysk.Controls.Add(this.radDysk1000);
            this.groupBoxDysk.Controls.Add(this.radDysk500);
            this.groupBoxDysk.Controls.Add(this.radDysk240);
            this.groupBoxDysk.Location = new System.Drawing.Point(20, 90);
            this.groupBoxDysk.Size = new System.Drawing.Size(200, 100);
            this.groupBoxDysk.Text = "Wybierz dysk";
            // radDysk240
            this.radDysk240.Location = new System.Drawing.Point(15, 25);
            this.radDysk240.Text = "240 GB SSD (150 zł)";
            this.radDysk240.Checked = true;
            // radDysk500
            this.radDysk500.Location = new System.Drawing.Point(15, 45);
            this.radDysk500.Text = "500 GB SATA (200 zł)";
            // radDysk1000
            this.radDysk1000.Location = new System.Drawing.Point(15, 65);
            this.radDysk1000.Size = new System.Drawing.Size(150, 20);
            this.radDysk1000.Text = "1000 GB SATA (350 zł)";
            // btnOK
            this.btnOK.Location = new System.Drawing.Point(20, 210);
            this.btnOK.Text = "OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // btnAnuluj
            this.btnAnuluj.Location = new System.Drawing.Point(120, 210);
            this.btnAnuluj.Text = "Anuluj";
            this.btnAnuluj.Click += new System.EventHandler(this.btnAnuluj_Click);
            // FormKomputer
            this.ClientSize = new System.Drawing.Size(250, 250);
            this.Controls.Add(this.btnAnuluj);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.groupBoxDysk);
            this.Controls.Add(this.cmbProcesor);
            this.Controls.Add(this.lblProcesor);
            this.Name = "FormKomputer";
            this.Text = "Komputer";
            this.groupBoxDysk.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.ComboBox cmbProcesor;
        private System.Windows.Forms.Label lblProcesor;
        private System.Windows.Forms.GroupBox groupBoxDysk;
        private System.Windows.Forms.RadioButton radDysk1000;
        private System.Windows.Forms.RadioButton radDysk500;
        private System.Windows.Forms.RadioButton radDysk240;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnAnuluj;
    }
}