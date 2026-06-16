namespace lab6
{
    partial class HyraxWindow
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            statusTime = new System.Windows.Forms.Label();
            statusScore = new System.Windows.Forms.Label();
            mainClock = new System.Windows.Forms.Timer(components);
            spawnCycle = new System.Windows.Forms.Timer(components);
            hideCycle = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // statusTime
            // 
            statusTime.AutoSize = true;
            statusTime.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            statusTime.ForeColor = System.Drawing.Color.DarkRed;
            statusTime.Location = new System.Drawing.Point(25, 415);
            statusTime.Name = "statusTime";
            statusTime.Size = new System.Drawing.Size(106, 24);
            statusTime.TabIndex = 1;
            statusTime.Text = "Czas: --";
            // 
            // statusScore
            // 
            statusScore.AutoSize = true;
            statusScore.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            statusScore.ForeColor = System.Drawing.Color.DarkGreen;
            statusScore.Location = new System.Drawing.Point(180, 415);
            statusScore.Name = "statusScore";
            statusScore.Size = new System.Drawing.Size(130, 24);
            statusScore.TabIndex = 0;
            statusScore.Text = "Zebrane: 0";
            // 
            // mainClock
            // 
            mainClock.Interval = 1000;
            mainClock.Tick += mainClock_Tick;
            // 
            // spawnCycle
            // 
            spawnCycle.Interval = 3000;
            spawnCycle.Tick += spawnCycle_Tick;
            // 
            // hideCycle
            // 
            hideCycle.Interval = 1000;
            hideCycle.Tick += hideCycle_Tick;
            // 
            // HyraxWindow
            // 
            ClientSize = new System.Drawing.Size(780, 480);
            Controls.Add(statusScore);
            Controls.Add(statusTime);
            Name = "HyraxWindow";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Złap Hyraxy";
            Load += HyraxWindow_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label statusTime;
        private System.Windows.Forms.Label statusScore;
        private System.Windows.Forms.Timer mainClock;
        private System.Windows.Forms.Timer spawnCycle;
        private System.Windows.Forms.Timer hideCycle;
    }
}