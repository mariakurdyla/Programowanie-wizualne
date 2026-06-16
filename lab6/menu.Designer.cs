namespace lab6
{
    partial class Menu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            playBtn = new Button();
            optsBtn = new Button();
            quitBtn = new Button();
            mainTitle = new Label();
            rankBtn = new Button();
            SuspendLayout();
            // 
            // playBtn
            // 
            playBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            playBtn.Location = new Point(20, 80);
            playBtn.Name = "playBtn";
            playBtn.Size = new Size(360, 60);
            playBtn.TabIndex = 3;
            playBtn.Text = "START";
            playBtn.Click += playBtn_Click;
            // 
            // optsBtn
            // 
            optsBtn.Location = new Point(20, 150);
            optsBtn.Name = "optsBtn";
            optsBtn.Size = new Size(99, 45);
            optsBtn.TabIndex = 2;
            optsBtn.Text = "OPCJE";
            optsBtn.Click += optsBtn_Click;
            // 
            // quitBtn
            // 
            quitBtn.Location = new Point(281, 150);
            quitBtn.Name = "quitBtn";
            quitBtn.Size = new Size(99, 45);
            quitBtn.TabIndex = 0;
            quitBtn.Text = "WYJŚCIE";
            quitBtn.Click += quitBtn_Click;
            // 
            // mainTitle
            // 
            mainTitle.Font = new Font("Arial", 22F, FontStyle.Bold);
            mainTitle.Location = new Point(20, 15);
            mainTitle.Name = "mainTitle";
            mainTitle.Size = new Size(360, 50);
            mainTitle.TabIndex = 4;
            mainTitle.Text = "ZŁAP HYRAXY";
            mainTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // rankBtn
            // 
            rankBtn.Location = new Point(151, 150);
            rankBtn.Name = "rankBtn";
            rankBtn.Size = new Size(99, 45);
            rankBtn.TabIndex = 1;
            rankBtn.Text = "TABELA";
            rankBtn.Click += rankBtn_Click;
            // 
            // Menu
            // 
            ClientSize = new Size(400, 220);
            Controls.Add(quitBtn);
            Controls.Add(rankBtn);
            Controls.Add(optsBtn);
            Controls.Add(playBtn);
            Controls.Add(mainTitle);
            Name = "Menu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Złap Hyraxy - Menu";
            ResumeLayout(false);
        }

        private System.Windows.Forms.Button playBtn;
        private System.Windows.Forms.Button optsBtn;
        private System.Windows.Forms.Button quitBtn;
        private System.Windows.Forms.Button rankBtn;
        private System.Windows.Forms.Label mainTitle;
    }
}