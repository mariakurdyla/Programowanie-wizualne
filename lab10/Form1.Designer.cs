namespace lab10
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button buttonOpenFiles;
        private System.Windows.Forms.Button buttonCsv;
        private System.Windows.Forms.Button buttonJson;
        private System.Windows.Forms.ListBox listBoxFasta;
        private System.Windows.Forms.TextBox textBoxInfo;
        private OxyPlot.WindowsForms.PlotView chartView;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonOpenFiles = new System.Windows.Forms.Button();
            this.buttonCsv = new System.Windows.Forms.Button();
            this.buttonJson = new System.Windows.Forms.Button();
            this.listBoxFasta = new System.Windows.Forms.ListBox();
            this.textBoxInfo = new System.Windows.Forms.TextBox();
            this.chartView = new OxyPlot.WindowsForms.PlotView();
            this.SuspendLayout();
            // 
            // buttonOpenFiles
            // 
            this.buttonOpenFiles.BackColor = System.Drawing.Color.LightSkyBlue;
            this.buttonOpenFiles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonOpenFiles.Location = new System.Drawing.Point(12, 12);
            this.buttonOpenFiles.Name = "buttonOpenFiles";
            this.buttonOpenFiles.Size = new System.Drawing.Size(120, 45);
            this.buttonOpenFiles.TabIndex = 0;
            this.buttonOpenFiles.Text = "Wczytaj Pliki";
            this.buttonOpenFiles.UseVisualStyleBackColor = false;
            this.buttonOpenFiles.Click += new System.EventHandler(this.buttonOpenFiles_Click);
            // 
            // buttonCsv
            // 
            this.buttonCsv.Location = new System.Drawing.Point(12, 63);
            this.buttonCsv.Name = "buttonCsv";
            this.buttonCsv.Size = new System.Drawing.Size(120, 45);
            this.buttonCsv.TabIndex = 1;
            this.buttonCsv.Text = "Do CSV";
            this.buttonCsv.UseVisualStyleBackColor = true;
            this.buttonCsv.Click += new System.EventHandler(this.buttonCsv_Click);
            // 
            // buttonJson
            // 
            this.buttonJson.Location = new System.Drawing.Point(12, 114);
            this.buttonJson.Name = "buttonJson";
            this.buttonJson.Size = new System.Drawing.Size(120, 45);
            this.buttonJson.TabIndex = 2;
            this.buttonJson.Text = "Do JSON";
            this.buttonJson.UseVisualStyleBackColor = true;
            this.buttonJson.Click += new System.EventHandler(this.buttonJson_Click);
            // 
            // listBoxFasta
            // 
            this.listBoxFasta.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listBoxFasta.FormattingEnabled = true;
            this.listBoxFasta.ItemHeight = 15;
            this.listBoxFasta.Location = new System.Drawing.Point(140, 12);
            this.listBoxFasta.Name = "listBoxFasta";
            this.listBoxFasta.Size = new System.Drawing.Size(250, 424);
            this.listBoxFasta.TabIndex = 3;
            this.listBoxFasta.SelectedIndexChanged += new System.EventHandler(this.listBoxFasta_SelectedIndexChanged);
            // 
            // textBoxInfo
            // 
            this.textBoxInfo.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxInfo.Font = new System.Drawing.Font("Courier New", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxInfo.Location = new System.Drawing.Point(400, 12);
            this.textBoxInfo.Multiline = true;
            this.textBoxInfo.Name = "textBoxInfo";
            this.textBoxInfo.ReadOnly = true;
            this.textBoxInfo.Size = new System.Drawing.Size(460, 180);
            this.textBoxInfo.TabIndex = 4;
            // 
            // chartView
            // 
            this.chartView.BackColor = System.Drawing.Color.White;
            this.chartView.Location = new System.Drawing.Point(400, 200);
            this.chartView.Name = "chartView";
            this.chartView.PanCursor = System.Windows.Forms.Cursors.Hand;
            this.chartView.Size = new System.Drawing.Size(460, 236);
            this.chartView.TabIndex = 5;
            this.chartView.ZoomHorizontalCursor = System.Windows.Forms.Cursors.SizeWE;
            this.chartView.ZoomRectangleCursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.chartView.ZoomVerticalCursor = System.Windows.Forms.Cursors.SizeNS;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(874, 451);
            this.Controls.Add(this.chartView);
            this.Controls.Add(this.textBoxInfo);
            this.Controls.Add(this.listBoxFasta);
            this.Controls.Add(this.buttonJson);
            this.Controls.Add(this.buttonCsv);
            this.Controls.Add(this.buttonOpenFiles);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Analiza FASTA";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}