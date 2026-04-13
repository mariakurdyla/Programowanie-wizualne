namespace lab4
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

        private void InitializeComponent()
        {
            this.pictureBoxImage = new System.Windows.Forms.PictureBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnRotate = new System.Windows.Forms.Button();
            this.groupBoxRotate = new System.Windows.Forms.GroupBox();
            this.rb270 = new System.Windows.Forms.RadioButton();
            this.rb180 = new System.Windows.Forms.RadioButton();
            this.rb90 = new System.Windows.Forms.RadioButton();
            this.btnInvertColors = new System.Windows.Forms.Button();
            this.btnUpsideDown = new System.Windows.Forms.Button();
            this.btnOnlyGreen = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImage)).BeginInit();
            this.groupBoxRotate.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBoxImage
            // 
            this.pictureBoxImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxImage.Location = new System.Drawing.Point(150, 12);
            this.pictureBoxImage.Name = "pictureBoxImage";
            this.pictureBoxImage.Size = new System.Drawing.Size(400, 400);
            this.pictureBoxImage.TabIndex = 0;
            this.pictureBoxImage.TabStop = false;
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(12, 382);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(120, 30);
            this.btnLoad.TabIndex = 1;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnRotate
            // 
            this.btnRotate.BackColor = System.Drawing.Color.LightPink;
            this.btnRotate.Location = new System.Drawing.Point(12, 118);
            this.btnRotate.Name = "btnRotate";
            this.btnRotate.Size = new System.Drawing.Size(120, 30);
            this.btnRotate.TabIndex = 2;
            this.btnRotate.Text = "Rotate";
            this.btnRotate.UseVisualStyleBackColor = false;
            this.btnRotate.Click += new System.EventHandler(this.btnRotate_Click);
            // 
            // groupBoxRotate
            // 
            this.groupBoxRotate.Controls.Add(this.rb270);
            this.groupBoxRotate.Controls.Add(this.rb180);
            this.groupBoxRotate.Controls.Add(this.rb90);
            this.groupBoxRotate.Location = new System.Drawing.Point(12, 12);
            this.groupBoxRotate.Name = "groupBoxRotate";
            this.groupBoxRotate.Size = new System.Drawing.Size(120, 100);
            this.groupBoxRotate.TabIndex = 6;
            this.groupBoxRotate.TabStop = false;
            // 
            // rb270
            // 
            this.rb270.AutoSize = true;
            this.rb270.Location = new System.Drawing.Point(15, 65);
            this.rb270.Name = "rb270";
            this.rb270.Size = new System.Drawing.Size(43, 17);
            this.rb270.TabIndex = 2;
            this.rb270.Text = "270°";
            this.rb270.UseVisualStyleBackColor = true;
            // 
            // rb180
            // 
            this.rb180.AutoSize = true;
            this.rb180.Location = new System.Drawing.Point(15, 42);
            this.rb180.Name = "rb180";
            this.rb180.Size = new System.Drawing.Size(43, 17);
            this.rb180.TabIndex = 1;
            this.rb180.Text = "180°";
            this.rb180.UseVisualStyleBackColor = true;
            // 
            // rb90
            // 
            this.rb90.AutoSize = true;
            this.rb90.Checked = true;
            this.rb90.Location = new System.Drawing.Point(15, 19);
            this.rb90.Name = "rb90";
            this.rb90.Size = new System.Drawing.Size(37, 17);
            this.rb90.TabIndex = 0;
            this.rb90.TabStop = true;
            this.rb90.Text = "90°";
            this.rb90.UseVisualStyleBackColor = true;
            // 
            // btnInvertColors
            // 
            this.btnInvertColors.BackColor = System.Drawing.Color.LightBlue;
            this.btnInvertColors.Location = new System.Drawing.Point(12, 164);
            this.btnInvertColors.Name = "btnInvertColors";
            this.btnInvertColors.Size = new System.Drawing.Size(120, 30);
            this.btnInvertColors.TabIndex = 3;
            this.btnInvertColors.Text = "Invert Colors";
            this.btnInvertColors.UseVisualStyleBackColor = false;
            this.btnInvertColors.Click += new System.EventHandler(this.btnInvertColors_Click);
            // 
            // btnUpsideDown
            // 
            this.btnUpsideDown.BackColor = System.Drawing.Color.LightBlue;
            this.btnUpsideDown.Location = new System.Drawing.Point(12, 200);
            this.btnUpsideDown.Name = "btnUpsideDown";
            this.btnUpsideDown.Size = new System.Drawing.Size(120, 30);
            this.btnUpsideDown.TabIndex = 4;
            this.btnUpsideDown.Text = "Upside Down";
            this.btnUpsideDown.UseVisualStyleBackColor = false;
            this.btnUpsideDown.Click += new System.EventHandler(this.btnUpsideDown_Click);
            // 
            // btnOnlyGreen
            // 
            this.btnOnlyGreen.BackColor = System.Drawing.Color.LightGreen;
            this.btnOnlyGreen.Location = new System.Drawing.Point(12, 246);
            this.btnOnlyGreen.Name = "btnOnlyGreen";
            this.btnOnlyGreen.Size = new System.Drawing.Size(120, 30);
            this.btnOnlyGreen.TabIndex = 5;
            this.btnOnlyGreen.Text = "OnlyGreen";
            this.btnOnlyGreen.UseVisualStyleBackColor = false;
            this.btnOnlyGreen.Click += new System.EventHandler(this.btnOnlyGreen_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(570, 430);
            this.Controls.Add(this.btnOnlyGreen);
            this.Controls.Add(this.btnUpsideDown);
            this.Controls.Add(this.btnInvertColors);
            this.Controls.Add(this.groupBoxRotate);
            this.Controls.Add(this.btnRotate);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.pictureBoxImage);
            this.Name = "Form1";
            this.Text = "Image Editor (Merged)";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImage)).EndInit();
            this.groupBoxRotate.ResumeLayout(false);
            this.groupBoxRotate.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.PictureBox pictureBoxImage;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnRotate;
        private System.Windows.Forms.GroupBox groupBoxRotate;
        private System.Windows.Forms.RadioButton rb270;
        private System.Windows.Forms.RadioButton rb180;
        private System.Windows.Forms.RadioButton rb90;
        private System.Windows.Forms.Button btnInvertColors;
        private System.Windows.Forms.Button btnUpsideDown;
        private System.Windows.Forms.Button btnOnlyGreen;
    }
}