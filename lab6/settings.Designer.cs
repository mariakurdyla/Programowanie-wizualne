namespace lab6
{
    partial class Settings
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            valX = new System.Windows.Forms.NumericUpDown();
            valY = new System.Windows.Forms.NumericUpDown();
            valHyrax = new System.Windows.Forms.NumericUpDown();
            valRaccoon = new System.Windows.Forms.NumericUpDown();
            valCroc = new System.Windows.Forms.NumericUpDown();
            valTime = new System.Windows.Forms.NumericUpDown();
            confirmBtn = new System.Windows.Forms.Button();
            infoX = new System.Windows.Forms.Label();
            infoY = new System.Windows.Forms.Label();
            infoHyrax = new System.Windows.Forms.Label();
            infoRaccoon = new System.Windows.Forms.Label();
            infoCroc = new System.Windows.Forms.Label();
            infoTime = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)valX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)valY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)valHyrax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)valRaccoon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)valCroc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)valTime).BeginInit();
            SuspendLayout();
            // 
            // valX
            // 
            valX.Location = new System.Drawing.Point(210, 20);
            valX.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            valX.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            valX.Name = "valX";
            valX.Size = new System.Drawing.Size(100, 23);
            valX.TabIndex = 1;
            valX.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // valY
            // 
            valY.Location = new System.Drawing.Point(210, 55);
            valY.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            valY.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            valY.Name = "valY";
            valY.Size = new System.Drawing.Size(100, 23);
            valY.TabIndex = 3;
            valY.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // valHyrax
            // 
            valHyrax.Location = new System.Drawing.Point(210, 90);
            valHyrax.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            valHyrax.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            valHyrax.Name = "valHyrax";
            valHyrax.Size = new System.Drawing.Size(100, 23);
            valHyrax.TabIndex = 5;
            valHyrax.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // valRaccoon
            // 
            valRaccoon.Location = new System.Drawing.Point(210, 125);
            valRaccoon.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            valRaccoon.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            valRaccoon.Name = "valRaccoon";
            valRaccoon.Size = new System.Drawing.Size(100, 23);
            valRaccoon.TabIndex = 7;
            valRaccoon.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // valCroc
            // 
            valCroc.Location = new System.Drawing.Point(210, 160);
            valCroc.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            valCroc.Name = "valCroc";
            valCroc.Size = new System.Drawing.Size(100, 23);
            valCroc.TabIndex = 9;
            // 
            // valTime
            // 
            valTime.Location = new System.Drawing.Point(210, 195);
            valTime.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            valTime.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            valTime.Name = "valTime";
            valTime.Size = new System.Drawing.Size(100, 23);
            valTime.TabIndex = 11;
            valTime.Value = new decimal(new int[] { 37, 0, 0, 0 });
            // 
            // confirmBtn
            // 
            confirmBtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            confirmBtn.Location = new System.Drawing.Point(90, 240);
            confirmBtn.Name = "confirmBtn";
            confirmBtn.Size = new System.Drawing.Size(150, 45);
            confirmBtn.TabIndex = 12;
            confirmBtn.Text = "AKCEPTUJ";
            confirmBtn.Click += confirmBtn_Click;
            // 
            // infoX
            // 
            infoX.Location = new System.Drawing.Point(20, 22);
            infoX.Name = "infoX";
            infoX.Size = new System.Drawing.Size(180, 20);
            infoX.TabIndex = 0;
            infoX.Text = "Szerokość (X):";
            // 
            // infoY
            // 
            infoY.Location = new System.Drawing.Point(20, 57);
            infoY.Name = "infoY";
            infoY.Size = new System.Drawing.Size(180, 20);
            infoY.TabIndex = 2;
            infoY.Text = "Wysokość (Y):";
            // 
            // infoHyrax
            // 
            infoHyrax.Location = new System.Drawing.Point(20, 92);
            infoHyrax.Name = "infoHyrax";
            infoHyrax.Size = new System.Drawing.Size(180, 20);
            infoHyrax.TabIndex = 4;
            infoHyrax.Text = "Ilość Hyraxów:";
            // 
            // infoRaccoon
            // 
            infoRaccoon.Location = new System.Drawing.Point(20, 127);
            infoRaccoon.Name = "infoRaccoon";
            infoRaccoon.Size = new System.Drawing.Size(180, 20);
            infoRaccoon.TabIndex = 6;
            infoRaccoon.Text = "Ilość Szopów:";
            // 
            // infoCroc
            // 
            infoCroc.Location = new System.Drawing.Point(20, 162);
            infoCroc.Name = "infoCroc";
            infoCroc.Size = new System.Drawing.Size(180, 20);
            infoCroc.TabIndex = 8;
            infoCroc.Text = "Ilość Krokodyli:";
            // 
            // infoTime
            // 
            infoTime.Location = new System.Drawing.Point(20, 197);
            infoTime.Name = "infoTime";
            infoTime.Size = new System.Drawing.Size(180, 20);
            infoTime.TabIndex = 10;
            infoTime.Text = "Limit czasu (s):";
            // 
            // Settings
            // 
            ClientSize = new System.Drawing.Size(340, 310);
            Controls.Add(confirmBtn);
            Controls.Add(valTime);
            Controls.Add(infoTime);
            Controls.Add(valCroc);
            Controls.Add(infoCroc);
            Controls.Add(valRaccoon);
            Controls.Add(infoRaccoon);
            Controls.Add(valHyrax);
            Controls.Add(infoHyrax);
            Controls.Add(valY);
            Controls.Add(infoY);
            Controls.Add(valX);
            Controls.Add(infoX);
            Name = "Settings";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Ustawienia Gry";
            ((System.ComponentModel.ISupportInitialize)valX).EndInit();
            ((System.ComponentModel.ISupportInitialize)valY).EndInit();
            ((System.ComponentModel.ISupportInitialize)valHyrax).EndInit();
            ((System.ComponentModel.ISupportInitialize)valRaccoon).EndInit();
            ((System.ComponentModel.ISupportInitialize)valCroc).EndInit();
            ((System.ComponentModel.ISupportInitialize)valTime).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.NumericUpDown valX;
        private System.Windows.Forms.NumericUpDown valY;
        private System.Windows.Forms.NumericUpDown valHyrax;
        private System.Windows.Forms.NumericUpDown valRaccoon;
        private System.Windows.Forms.NumericUpDown valCroc;
        private System.Windows.Forms.NumericUpDown valTime;
        private System.Windows.Forms.Button confirmBtn;
        private System.Windows.Forms.Label infoX;
        private System.Windows.Forms.Label infoY;
        private System.Windows.Forms.Label infoHyrax;
        private System.Windows.Forms.Label infoRaccoon;
        private System.Windows.Forms.Label infoCroc;
        private System.Windows.Forms.Label infoTime;
    }
}