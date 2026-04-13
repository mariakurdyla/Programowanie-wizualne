namespace lab3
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnDodaj = new System.Windows.Forms.Button();
            this.btnUsun = new System.Windows.Forms.Button();
            this.btnZapiszCsv = new System.Windows.Forms.Button();
            this.btnOdczytajCsv = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(550, 300);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnDodaj
            // 
            this.btnDodaj.Location = new System.Drawing.Point(580, 12);
            this.btnDodaj.Name = "btnDodaj";
            this.btnDodaj.Size = new System.Drawing.Size(100, 40);
            this.btnDodaj.TabIndex = 1;
            this.btnDodaj.Text = "Dodaj";
            this.btnDodaj.UseVisualStyleBackColor = true;
            this.btnDodaj.Click += new System.EventHandler(this.btnDodaj_Click);
            // 
            // btnUsun
            // 
            this.btnUsun.Location = new System.Drawing.Point(580, 60);
            this.btnUsun.Name = "btnUsun";
            this.btnUsun.Size = new System.Drawing.Size(100, 40);
            this.btnUsun.TabIndex = 2;
            this.btnUsun.Text = "Usuń";
            this.btnUsun.UseVisualStyleBackColor = true;
            this.btnUsun.Click += new System.EventHandler(this.btnUsun_Click);
            // 
            // btnZapiszCsv
            // 
            this.btnZapiszCsv.Location = new System.Drawing.Point(12, 330);
            this.btnZapiszCsv.Name = "btnZapiszCsv";
            this.btnZapiszCsv.Size = new System.Drawing.Size(120, 40);
            this.btnZapiszCsv.TabIndex = 3;
            this.btnZapiszCsv.Text = "Zapis do .csv";
            this.btnZapiszCsv.UseVisualStyleBackColor = true;
            this.btnZapiszCsv.Click += new System.EventHandler(this.btnZapiszCsv_Click);
            // 
            // btnOdczytajCsv
            // 
            this.btnOdczytajCsv.Location = new System.Drawing.Point(150, 330);
            this.btnOdczytajCsv.Name = "btnOdczytajCsv";
            this.btnOdczytajCsv.Size = new System.Drawing.Size(120, 40);
            this.btnOdczytajCsv.TabIndex = 4;
            this.btnOdczytajCsv.Text = "Odczyt z .csv";
            this.btnOdczytajCsv.UseVisualStyleBackColor = true;
            this.btnOdczytajCsv.Click += new System.EventHandler(this.btnOdczytajCsv_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 390);
            this.Controls.Add(this.btnOdczytajCsv);
            this.Controls.Add(this.btnZapiszCsv);
            this.Controls.Add(this.btnUsun);
            this.Controls.Add(this.btnDodaj);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Zarządzanie Pracownikami";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnDodaj;
        private System.Windows.Forms.Button btnUsun;
        private System.Windows.Forms.Button btnZapiszCsv;
        private System.Windows.Forms.Button btnOdczytajCsv;
    }
}