namespace lab9
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            buttonSave = new Button();
            buttonLoad = new Button();
            dataGridWnioski = new DataGridView();
            lblIndeks = new Label();
            tbIndeks = new TextBox();
            lblStudent = new Label();
            tbStudent = new TextBox();
            lblSemestr = new Label();
            tbSemestr = new TextBox();
            lblRok = new Label();
            tbRok = new TextBox();
            lblKierunek = new Label();
            tbKierunek = new TextBox();
            lblStopien = new Label();
            tbStopien = new TextBox();
            lblData = new Label();
            tbData = new TextBox();
            lblPrzedmiot = new Label();
            tbPrzedmiot = new TextBox();
            lblProwadzacy = new Label();
            tbProwadzacy = new TextBox();
            lblPunkty = new Label();
            tbPunkty = new TextBox();
            lblPowod = new Label();
            tbPowod = new TextBox();
            lblDecyzja = new Label();
            tbDecyzja = new TextBox();
            lblKom1 = new Label();
            tbKomisja1 = new TextBox();
            lblKom2 = new Label();
            tbKomisja2 = new TextBox();
            lblKom3 = new Label();
            tbKomisja3 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridWnioski).BeginInit();
            SuspendLayout();
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(126, 455);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(107, 30);
            buttonSave.TabIndex = 30;
            buttonSave.Text = "Dodaj wniosek";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonLoad
            // 
            buttonLoad.Location = new Point(252, 455);
            buttonLoad.Name = "buttonLoad";
            buttonLoad.Size = new Size(107, 30);
            buttonLoad.TabIndex = 31;
            buttonLoad.Text = "Pobierz bazę";
            buttonLoad.UseVisualStyleBackColor = true;
            buttonLoad.Click += buttonLoad_Click;
            // 
            // dataGridWnioski
            // 
            dataGridWnioski.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridWnioski.Location = new Point(374, 20);
            dataGridWnioski.Name = "dataGridWnioski";
            dataGridWnioski.Size = new Size(1139, 465);
            dataGridWnioski.TabIndex = 32;
            // 
            // lblIndeks
            // 
            lblIndeks.AutoSize = true;
            lblIndeks.Location = new Point(8, 23);
            lblIndeks.Name = "lblIndeks";
            lblIndeks.Size = new Size(67, 15);
            lblIndeks.TabIndex = 29;
            lblIndeks.Text = "Nr albumu:";
            // 
            // tbIndeks
            // 
            tbIndeks.Location = new Point(126, 20);
            tbIndeks.Name = "tbIndeks";
            tbIndeks.Size = new Size(233, 23);
            tbIndeks.TabIndex = 28;
            // 
            // lblStudent
            // 
            lblStudent.AutoSize = true;
            lblStudent.Location = new Point(8, 52);
            lblStudent.Name = "lblStudent";
            lblStudent.Size = new Size(90, 15);
            lblStudent.TabIndex = 27;
            lblStudent.Text = "Imię i nazwisko:";
            // 
            // tbStudent
            // 
            tbStudent.Location = new Point(126, 49);
            tbStudent.Name = "tbStudent";
            tbStudent.Size = new Size(233, 23);
            tbStudent.TabIndex = 26;
            // 
            // lblSemestr
            // 
            lblSemestr.AutoSize = true;
            lblSemestr.Location = new Point(8, 81);
            lblSemestr.Name = "lblSemestr";
            lblSemestr.Size = new Size(52, 15);
            lblSemestr.TabIndex = 25;
            lblSemestr.Text = "Semestr:";
            // 
            // tbSemestr
            // 
            tbSemestr.Location = new Point(126, 78);
            tbSemestr.Name = "tbSemestr";
            tbSemestr.Size = new Size(233, 23);
            tbSemestr.TabIndex = 24;
            // 
            // lblRok
            // 
            lblRok.AutoSize = true;
            lblRok.Location = new Point(8, 110);
            lblRok.Name = "lblRok";
            lblRok.Size = new Size(30, 15);
            lblRok.TabIndex = 23;
            lblRok.Text = "Rok:";
            // 
            // tbRok
            // 
            tbRok.Location = new Point(126, 107);
            tbRok.Name = "tbRok";
            tbRok.Size = new Size(233, 23);
            tbRok.TabIndex = 22;
            // 
            // lblKierunek
            // 
            lblKierunek.AutoSize = true;
            lblKierunek.Location = new Point(8, 139);
            lblKierunek.Name = "lblKierunek";
            lblKierunek.Size = new Size(56, 15);
            lblKierunek.TabIndex = 21;
            lblKierunek.Text = "Kierunek:";
            // 
            // tbKierunek
            // 
            tbKierunek.Location = new Point(126, 136);
            tbKierunek.Name = "tbKierunek";
            tbKierunek.Size = new Size(233, 23);
            tbKierunek.TabIndex = 20;
            // 
            // lblStopien
            // 
            lblStopien.AutoSize = true;
            lblStopien.Location = new Point(8, 168);
            lblStopien.Name = "lblStopien";
            lblStopien.Size = new Size(50, 15);
            lblStopien.TabIndex = 19;
            lblStopien.Text = "Stopień:";
            // 
            // tbStopien
            // 
            tbStopien.Location = new Point(126, 165);
            tbStopien.Name = "tbStopien";
            tbStopien.Size = new Size(233, 23);
            tbStopien.TabIndex = 18;
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.Location = new Point(8, 197);
            lblData.Name = "lblData";
            lblData.Size = new Size(84, 15);
            lblData.TabIndex = 17;
            lblData.Text = "Data (Poznań):";
            // 
            // tbData
            // 
            tbData.Location = new Point(126, 194);
            tbData.Name = "tbData";
            tbData.Size = new Size(233, 23);
            tbData.TabIndex = 16;
            // 
            // lblPrzedmiot
            // 
            lblPrzedmiot.AutoSize = true;
            lblPrzedmiot.Location = new Point(8, 226);
            lblPrzedmiot.Name = "lblPrzedmiot";
            lblPrzedmiot.Size = new Size(64, 15);
            lblPrzedmiot.TabIndex = 15;
            lblPrzedmiot.Text = "Przedmiot:";
            // 
            // tbPrzedmiot
            // 
            tbPrzedmiot.Location = new Point(126, 223);
            tbPrzedmiot.Name = "tbPrzedmiot";
            tbPrzedmiot.Size = new Size(233, 23);
            tbPrzedmiot.TabIndex = 14;
            // 
            // lblProwadzacy
            // 
            lblProwadzacy.AutoSize = true;
            lblProwadzacy.Location = new Point(8, 255);
            lblProwadzacy.Name = "lblProwadzacy";
            lblProwadzacy.Size = new Size(77, 15);
            lblProwadzacy.TabIndex = 13;
            lblProwadzacy.Text = "Prowadzący:";
            lblProwadzacy.Click += lblProwadzacy_Click;
            // 
            // tbProwadzacy
            // 
            tbProwadzacy.Location = new Point(126, 252);
            tbProwadzacy.Name = "tbProwadzacy";
            tbProwadzacy.Size = new Size(233, 23);
            tbProwadzacy.TabIndex = 12;
            // 
            // lblPunkty
            // 
            lblPunkty.AutoSize = true;
            lblPunkty.Location = new Point(8, 284);
            lblPunkty.Name = "lblPunkty";
            lblPunkty.Size = new Size(76, 15);
            lblPunkty.TabIndex = 11;
            lblPunkty.Text = "Punkty ECTS:";
            // 
            // tbPunkty
            // 
            tbPunkty.Location = new Point(126, 281);
            tbPunkty.Name = "tbPunkty";
            tbPunkty.Size = new Size(233, 23);
            tbPunkty.TabIndex = 10;
            // 
            // lblPowod
            // 
            lblPowod.AutoSize = true;
            lblPowod.Location = new Point(8, 313);
            lblPowod.Name = "lblPowod";
            lblPowod.Size = new Size(79, 15);
            lblPowod.TabIndex = 9;
            lblPowod.Text = "Uzasadnienie:";
            // 
            // tbPowod
            // 
            tbPowod.Location = new Point(126, 310);
            tbPowod.Name = "tbPowod";
            tbPowod.Size = new Size(233, 23);
            tbPowod.TabIndex = 8;
            // 
            // lblDecyzja
            // 
            lblDecyzja.AutoSize = true;
            lblDecyzja.Location = new Point(8, 342);
            lblDecyzja.Name = "lblDecyzja";
            lblDecyzja.Size = new Size(99, 15);
            lblDecyzja.TabIndex = 7;
            lblDecyzja.Text = "Decyzja dziekana:";
            // 
            // tbDecyzja
            // 
            tbDecyzja.Location = new Point(126, 339);
            tbDecyzja.Name = "tbDecyzja";
            tbDecyzja.Size = new Size(233, 23);
            tbDecyzja.TabIndex = 6;
            // 
            // lblKom1
            // 
            lblKom1.AutoSize = true;
            lblKom1.Location = new Point(8, 371);
            lblKom1.Name = "lblKom1";
            lblKom1.Size = new Size(104, 15);
            lblKom1.TabIndex = 5;
            lblKom1.Text = "Komisja (osoba 1):";
            // 
            // tbKomisja1
            // 
            tbKomisja1.Location = new Point(126, 368);
            tbKomisja1.Name = "tbKomisja1";
            tbKomisja1.Size = new Size(233, 23);
            tbKomisja1.TabIndex = 4;
            // 
            // lblKom2
            // 
            lblKom2.AutoSize = true;
            lblKom2.Location = new Point(8, 400);
            lblKom2.Name = "lblKom2";
            lblKom2.Size = new Size(104, 15);
            lblKom2.TabIndex = 3;
            lblKom2.Text = "Komisja (osoba 2):";
            // 
            // tbKomisja2
            // 
            tbKomisja2.Location = new Point(126, 397);
            tbKomisja2.Name = "tbKomisja2";
            tbKomisja2.Size = new Size(233, 23);
            tbKomisja2.TabIndex = 2;
            // 
            // lblKom3
            // 
            lblKom3.AutoSize = true;
            lblKom3.Location = new Point(8, 429);
            lblKom3.Name = "lblKom3";
            lblKom3.Size = new Size(104, 15);
            lblKom3.TabIndex = 1;
            lblKom3.Text = "Komisja (osoba 3):";
            // 
            // tbKomisja3
            // 
            tbKomisja3.Location = new Point(126, 426);
            tbKomisja3.Name = "tbKomisja3";
            tbKomisja3.Size = new Size(233, 23);
            tbKomisja3.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1537, 504);
            Controls.Add(tbKomisja3);
            Controls.Add(lblKom3);
            Controls.Add(tbKomisja2);
            Controls.Add(lblKom2);
            Controls.Add(tbKomisja1);
            Controls.Add(lblKom1);
            Controls.Add(tbDecyzja);
            Controls.Add(lblDecyzja);
            Controls.Add(tbPowod);
            Controls.Add(lblPowod);
            Controls.Add(tbPunkty);
            Controls.Add(lblPunkty);
            Controls.Add(tbProwadzacy);
            Controls.Add(lblProwadzacy);
            Controls.Add(tbPrzedmiot);
            Controls.Add(lblPrzedmiot);
            Controls.Add(tbData);
            Controls.Add(lblData);
            Controls.Add(tbStopien);
            Controls.Add(lblStopien);
            Controls.Add(tbKierunek);
            Controls.Add(lblKierunek);
            Controls.Add(tbRok);
            Controls.Add(lblRok);
            Controls.Add(tbSemestr);
            Controls.Add(lblSemestr);
            Controls.Add(tbStudent);
            Controls.Add(lblStudent);
            Controls.Add(tbIndeks);
            Controls.Add(lblIndeks);
            Controls.Add(dataGridWnioski);
            Controls.Add(buttonLoad);
            Controls.Add(buttonSave);
            Name = "Form1";
            Text = "System Wniosków Komisyjnych";
            ((System.ComponentModel.ISupportInitialize)dataGridWnioski).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonLoad;
        private System.Windows.Forms.DataGridView dataGridWnioski;
        private System.Windows.Forms.Label lblIndeks;
        private System.Windows.Forms.TextBox tbIndeks;
        private System.Windows.Forms.Label lblStudent;
        private System.Windows.Forms.TextBox tbStudent;
        private System.Windows.Forms.Label lblSemestr;
        private System.Windows.Forms.TextBox tbSemestr;
        private System.Windows.Forms.Label lblRok;
        private System.Windows.Forms.TextBox tbRok;
        private System.Windows.Forms.Label lblKierunek;
        private System.Windows.Forms.TextBox tbKierunek;
        private System.Windows.Forms.Label lblStopien;
        private System.Windows.Forms.TextBox tbStopien;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.TextBox tbData;
        private System.Windows.Forms.Label lblPrzedmiot;
        private System.Windows.Forms.TextBox tbPrzedmiot;
        private System.Windows.Forms.Label lblProwadzacy;
        private System.Windows.Forms.TextBox tbProwadzacy;
        private System.Windows.Forms.Label lblPunkty;
        private System.Windows.Forms.TextBox tbPunkty;
        private System.Windows.Forms.Label lblPowod;
        private System.Windows.Forms.TextBox tbPowod;
        private System.Windows.Forms.Label lblDecyzja;
        private System.Windows.Forms.TextBox tbDecyzja;
        private System.Windows.Forms.Label lblKom1;
        private System.Windows.Forms.TextBox tbKomisja1;
        private System.Windows.Forms.Label lblKom2;
        private System.Windows.Forms.TextBox tbKomisja2;
        private System.Windows.Forms.Label lblKom3;
        private System.Windows.Forms.TextBox tbKomisja3;
    }
}