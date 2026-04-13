namespace lab3
{
    partial class FormDodaj
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblImie = new System.Windows.Forms.Label();
            this.lblNazwisko = new System.Windows.Forms.Label();
            this.lblWiek = new System.Windows.Forms.Label();
            this.lblStanowisko = new System.Windows.Forms.Label();
            this.txtImie = new System.Windows.Forms.TextBox();
            this.txtNazwisko = new System.Windows.Forms.TextBox();
            this.numWiek = new System.Windows.Forms.NumericUpDown();
            this.cmbStanowisko = new System.Windows.Forms.ComboBox();
            this.btnZatwierdz = new System.Windows.Forms.Button();
            this.btnAnuluj = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numWiek)).BeginInit();
            this.SuspendLayout();
            // 
            // lblImie
            // 
            this.lblImie.AutoSize = true;
            this.lblImie.Location = new System.Drawing.Point(150, 30);
            this.lblImie.Name = "lblImie";
            this.lblImie.Size = new System.Drawing.Size(26, 13);
            this.lblImie.TabIndex = 0;
            this.lblImie.Text = "Imię";
            // 
            // lblNazwisko
            // 
            this.lblNazwisko.AutoSize = true;
            this.lblNazwisko.Location = new System.Drawing.Point(150, 70);
            this.lblNazwisko.Name = "lblNazwisko";
            this.lblNazwisko.Size = new System.Drawing.Size(53, 13);
            this.lblNazwisko.TabIndex = 1;
            this.lblNazwisko.Text = "Nazwisko";
            // 
            // lblWiek
            // 
            this.lblWiek.AutoSize = true;
            this.lblWiek.Location = new System.Drawing.Point(150, 110);
            this.lblWiek.Name = "lblWiek";
            this.lblWiek.Size = new System.Drawing.Size(32, 13);
            this.lblWiek.TabIndex = 2;
            this.lblWiek.Text = "Wiek";
            // 
            // lblStanowisko
            // 
            this.lblStanowisko.AutoSize = true;
            this.lblStanowisko.Location = new System.Drawing.Point(150, 150);
            this.lblStanowisko.Name = "lblStanowisko";
            this.lblStanowisko.Size = new System.Drawing.Size(62, 13);
            this.lblStanowisko.TabIndex = 3;
            this.lblStanowisko.Text = "Stanowisko";
            // 
            // txtImie
            // 
            this.txtImie.Location = new System.Drawing.Point(20, 27);
            this.txtImie.Name = "txtImie";
            this.txtImie.Size = new System.Drawing.Size(120, 20);
            this.txtImie.TabIndex = 4;
            // 
            // txtNazwisko
            // 
            this.txtNazwisko.Location = new System.Drawing.Point(20, 67);
            this.txtNazwisko.Name = "txtNazwisko";
            this.txtNazwisko.Size = new System.Drawing.Size(120, 20);
            this.txtNazwisko.TabIndex = 5;
            // 
            // numWiek
            // 
            this.numWiek.Location = new System.Drawing.Point(20, 107);
            this.numWiek.Minimum = new decimal(new int[] { 18, 0, 0, 0 });
            this.numWiek.Name = "numWiek";
            this.numWiek.Size = new System.Drawing.Size(120, 20);
            this.numWiek.TabIndex = 6;
            this.numWiek.Value = new decimal(new int[] { 18, 0, 0, 0 });
            // 
            // cmbStanowisko
            // 
            this.cmbStanowisko.FormattingEnabled = true;
            this.cmbStanowisko.Location = new System.Drawing.Point(20, 147);
            this.cmbStanowisko.Name = "cmbStanowisko";
            this.cmbStanowisko.Size = new System.Drawing.Size(120, 21);
            this.cmbStanowisko.TabIndex = 7;
            // 
            // btnZatwierdz
            // 
            this.btnZatwierdz.Location = new System.Drawing.Point(20, 200);
            this.btnZatwierdz.Name = "btnZatwierdz";
            this.btnZatwierdz.Size = new System.Drawing.Size(100, 30);
            this.btnZatwierdz.TabIndex = 8;
            this.btnZatwierdz.Text = "Zatwierdź";
            this.btnZatwierdz.UseVisualStyleBackColor = true;
            this.btnZatwierdz.Click += new System.EventHandler(this.btnZatwierdz_Click);
            // 
            // btnAnuluj
            // 
            this.btnAnuluj.Location = new System.Drawing.Point(130, 200);
            this.btnAnuluj.Name = "btnAnuluj";
            this.btnAnuluj.Size = new System.Drawing.Size(100, 30);
            this.btnAnuluj.TabIndex = 9;
            this.btnAnuluj.Text = "Anuluj";
            this.btnAnuluj.UseVisualStyleBackColor = true;
            this.btnAnuluj.Click += new System.EventHandler(this.btnAnuluj_Click);
            // 
            // FormDodaj
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(250, 250);
            this.Controls.Add(this.btnAnuluj);
            this.Controls.Add(this.btnZatwierdz);
            this.Controls.Add(this.cmbStanowisko);
            this.Controls.Add(this.numWiek);
            this.Controls.Add(this.txtNazwisko);
            this.Controls.Add(this.txtImie);
            this.Controls.Add(this.lblStanowisko);
            this.Controls.Add(this.lblWiek);
            this.Controls.Add(this.lblNazwisko);
            this.Controls.Add(this.lblImie);
            this.Name = "FormDodaj";
            this.Text = "Dodaj pracownika";
            ((System.ComponentModel.ISupportInitialize)(this.numWiek)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblImie;
        private System.Windows.Forms.Label lblNazwisko;
        private System.Windows.Forms.Label lblWiek;
        private System.Windows.Forms.Label lblStanowisko;
        private System.Windows.Forms.TextBox txtImie;
        private System.Windows.Forms.TextBox txtNazwisko;
        private System.Windows.Forms.NumericUpDown numWiek;
        private System.Windows.Forms.ComboBox cmbStanowisko;
        private System.Windows.Forms.Button btnZatwierdz;
        private System.Windows.Forms.Button btnAnuluj;
    }
}