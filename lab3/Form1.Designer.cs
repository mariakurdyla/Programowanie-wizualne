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
            dataGridView1 = new DataGridView();
            btnDodaj = new Button();
            btnUsun = new Button();
            btnZapiszCsv = new Button();
            btnOdczytajCsv = new Button();
            btnZapiszJson = new Button();
            btnOdczytajJson = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(14, 14);
            dataGridView1.Margin = new Padding(4, 3, 4, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(642, 346);
            dataGridView1.TabIndex = 0;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(677, 14);
            btnDodaj.Margin = new Padding(4, 3, 4, 3);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(117, 46);
            btnDodaj.TabIndex = 1;
            btnDodaj.Text = "Dodaj";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btnUsun
            // 
            btnUsun.Location = new Point(677, 69);
            btnUsun.Margin = new Padding(4, 3, 4, 3);
            btnUsun.Name = "btnUsun";
            btnUsun.Size = new Size(117, 46);
            btnUsun.TabIndex = 2;
            btnUsun.Text = "Usuń";
            btnUsun.UseVisualStyleBackColor = true;
            btnUsun.Click += btnUsun_Click;
            // 
            // btnZapiszCsv
            // 
            btnZapiszCsv.Location = new Point(14, 381);
            btnZapiszCsv.Margin = new Padding(4, 3, 4, 3);
            btnZapiszCsv.Name = "btnZapiszCsv";
            btnZapiszCsv.Size = new Size(140, 46);
            btnZapiszCsv.TabIndex = 3;
            btnZapiszCsv.Text = "Zapis do .csv";
            btnZapiszCsv.UseVisualStyleBackColor = true;
            btnZapiszCsv.Click += btnZapiszCsv_Click;
            // 
            // btnOdczytajCsv
            // 
            btnOdczytajCsv.Location = new Point(175, 381);
            btnOdczytajCsv.Margin = new Padding(4, 3, 4, 3);
            btnOdczytajCsv.Name = "btnOdczytajCsv";
            btnOdczytajCsv.Size = new Size(140, 46);
            btnOdczytajCsv.TabIndex = 4;
            btnOdczytajCsv.Text = "Odczyt z .csv";
            btnOdczytajCsv.UseVisualStyleBackColor = true;
            btnOdczytajCsv.Click += btnOdczytajCsv_Click;
            // 
            // btnZapiszJson
            // 
            btnZapiszJson.Location = new Point(359, 381);
            btnZapiszJson.Margin = new Padding(4, 3, 4, 3);
            btnZapiszJson.Name = "btnZapiszJson";
            btnZapiszJson.Size = new Size(140, 46);
            btnZapiszJson.TabIndex = 6;
            btnZapiszJson.Text = "Zapisz JSON";
            btnZapiszJson.UseVisualStyleBackColor = true;
            btnZapiszJson.Click += btnZapiszJson_Click;
            // 
            // btnOdczytajJson
            // 
            btnOdczytajJson.Location = new Point(516, 381);
            btnOdczytajJson.Margin = new Padding(4, 3, 4, 3);
            btnOdczytajJson.Name = "btnOdczytajJson";
            btnOdczytajJson.Size = new Size(140, 46);
            btnOdczytajJson.TabIndex = 5;
            btnOdczytajJson.Text = "Odczytaj JSON";
            btnOdczytajJson.UseVisualStyleBackColor = true;
            btnOdczytajJson.Click += btnOdczytajJson_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(817, 450);
            Controls.Add(btnOdczytajCsv);
            Controls.Add(btnZapiszCsv);
            Controls.Add(btnUsun);
            Controls.Add(btnDodaj);
            Controls.Add(dataGridView1);
            Controls.Add(btnOdczytajJson);
            Controls.Add(btnZapiszJson);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Zarządzanie Pracownikami";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnDodaj;
        private System.Windows.Forms.Button btnUsun;
        private System.Windows.Forms.Button btnZapiszCsv;
        private System.Windows.Forms.Button btnOdczytajCsv;
        private System.Windows.Forms.Button btnZapiszJson;
        private System.Windows.Forms.Button btnOdczytajJson;
    }
}