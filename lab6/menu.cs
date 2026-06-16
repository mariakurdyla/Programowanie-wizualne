using System;
using System.Windows.Forms;

namespace lab6
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void playBtn_Click(object sender, EventArgs e)
        {
            HyraxWindow gameSession = new HyraxWindow();
            this.Hide();
            gameSession.ShowDialog();
            this.Show();
        }

        private void rankBtn_Click(object sender, EventArgs e)
        {
            if (AppGlobals.MatchHistory.Count == 0)
            {
                MessageBox.Show("Brak zapisanych wyników.", "Historia", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string formattedScores = string.Join("\n", AppGlobals.MatchHistory);
            MessageBox.Show(formattedScores, "Historia Rozgrywek");
        }

        private void optsBtn_Click(object sender, EventArgs e)
        {
            Settings configForm = new Settings();
            configForm.ShowDialog();
        }

        private void quitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}