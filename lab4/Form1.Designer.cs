namespace lab4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.pictureBoxImage = new System.Windows.Forms.PictureBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnOnlyGreen = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImage)).BeginInit();
            this.SuspendLayout();
            // pictureBoxImage
            this.pictureBoxImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxImage.Location = new System.Drawing.Point(150, 12);
            this.pictureBoxImage.Size = new System.Drawing.Size(400, 400);
            // btnLoad
            this.btnLoad.Location = new System.Drawing.Point(12, 382);
            this.btnLoad.Size = new System.Drawing.Size(120, 30);
            this.btnLoad.Text = "Load";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // btnOnlyGreen
            this.btnOnlyGreen.BackColor = System.Drawing.Color.LightGreen;
            this.btnOnlyGreen.Location = new System.Drawing.Point(12, 246);
            this.btnOnlyGreen.Size = new System.Drawing.Size(120, 30);
            this.btnOnlyGreen.Text = "OnlyGreen";
            this.btnOnlyGreen.Click += new System.EventHandler(this.btnOnlyGreen_Click);
            // Form1
            this.ClientSize = new System.Drawing.Size(570, 430);
            this.Controls.Add(this.btnOnlyGreen);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.pictureBoxImage);
            this.Text = "Image Editor (Branch B)";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImage)).EndInit();
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.PictureBox pictureBoxImage; private System.Windows.Forms.Button btnLoad; private System.Windows.Forms.Button btnOnlyGreen;
    }
}