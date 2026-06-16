using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace lab6
{
    public enum EntityType { None, Hyrax, Raccoon, Croc, Clicked }

    public partial class HyraxWindow : Form
    {
        private Button[,] boardCells;
        private int matchScore = 0;
        private int secondsLeft;
        private int pointsToWin = 10;
        private Random randomizer = new Random();

        public HyraxWindow()
        {
            InitializeComponent();
            secondsLeft = AppGlobals.GameDuration;
            UpdateHUD();
            InitializeBoard();
        }

        private void HyraxWindow_Load(object sender, EventArgs e)
        {
            mainClock.Start();
            spawnCycle.Start();
        }

        private void InitializeBoard()
        {
            int btnScale = 70;
            boardCells = new Button[AppGlobals.GridWidth, AppGlobals.GridHeight];

            int padX = 25;
            int padY = 20;

            for (int col = 0; col < AppGlobals.GridWidth; col++)
            {
                for (int row = 0; row < AppGlobals.GridHeight; row++)
                {
                    var cell = new Button
                    {
                        Width = btnScale,
                        Height = btnScale,
                        Location = new Point(padX + (col * btnScale), padY + (row * btnScale)),
                        Tag = EntityType.None,
                        Font = new Font("Segoe UI", 8, FontStyle.Bold),
                        BackColor = Color.WhiteSmoke,
                        BackgroundImageLayout = ImageLayout.Zoom
                    };
                    cell.Click += CellInteraction;
                    WipeCell(cell);

                    boardCells[col, row] = cell;
                    this.Controls.Add(cell);
                }
            }

            int boardBottom = padY + (AppGlobals.GridHeight * btnScale);

            statusTime.Location = new Point(padX, boardBottom + 15);
            statusScore.Location = new Point(padX, boardBottom + 50);

            this.ClientSize = new Size(padX * 2 + (AppGlobals.GridWidth * btnScale), boardBottom + 95);
        }

        private void WipeCell(Button cell)
        {
            cell.BackgroundImage = Image.FromFile(@"zdj\kosz.jpg");
            cell.Text = string.Empty;
            cell.Tag = EntityType.None;
        }

        private void mainClock_Tick(object sender, EventArgs e)
        {
            secondsLeft--;
            UpdateHUD();

            if (secondsLeft <= 0)
            {
                TerminateMatch(false, "Czas się skończył!");
            }
        }

        private void spawnCycle_Tick(object sender, EventArgs e)
        {
            foreach (var cell in boardCells) WipeCell(cell);

            var availableSpaces = boardCells.Cast<Button>().ToList();

            DeployEntities(availableSpaces, AppGlobals.CountHyrax, EntityType.Hyrax, @"zdj\hyrax.jpg");
            DeployEntities(availableSpaces, AppGlobals.CountRaccoon, EntityType.Raccoon, @"zdj\szop.jpg");
            DeployEntities(availableSpaces, AppGlobals.CountCroc, EntityType.Croc, @"zdj\krokodyl.jpg");

            hideCycle.Start();
        }

        private void DeployEntities(List<Button> gridPool, int amount, EntityType entity, string imgPath)
        {
            for (int k = 0; k < amount; k++)
            {
                if (!gridPool.Any()) break;

                int rIdx = randomizer.Next(gridPool.Count);
                Button targetCell = gridPool[rIdx];

                targetCell.Tag = entity;
                targetCell.BackgroundImage = Image.FromFile(imgPath);

                gridPool.RemoveAt(rIdx);
            }
        }

        private void hideCycle_Tick(object sender, EventArgs e)
        {
            hideCycle.Stop();
            foreach (var cell in boardCells)
            {
                WipeCell(cell);
            }
        }

        private void CellInteraction(object sender, EventArgs e)
        {
            if (!(sender is Button clickedCell)) return;

            var entityType = (EntityType)clickedCell.Tag;

            if (entityType == EntityType.None || entityType == EntityType.Clicked) return;

            clickedCell.Tag = EntityType.Clicked;
            clickedCell.BackgroundImage = null;
            clickedCell.Text = "PAC!";

            switch (entityType)
            {
                case EntityType.Hyrax:
                    matchScore++;
                    if (matchScore >= pointsToWin)
                    {
                        TerminateMatch(true, "Złapałeś wszystkie hyraxy!");
                    }
                    break;
                case EntityType.Raccoon:
                    matchScore--;
                    break;
                case EntityType.Croc:
                    TerminateMatch(false, "Krokodyl Cię zjadł!");
                    return;
            }

            UpdateHUD();
        }

        private void UpdateHUD()
        {
            statusTime.Text = $"Czas: {secondsLeft}s";
            statusScore.Text = $"Zebrane: {matchScore}/{pointsToWin}";
        }

        private void TerminateMatch(bool isVictor, string msgText)
        {
            mainClock.Stop();
            spawnCycle.Stop();
            hideCycle.Stop();

            foreach (var cell in boardCells) cell.Enabled = false;

            string outcome = isVictor ? "WYGRANA" : "PRZEGRANA";
            int timeTaken = AppGlobals.GameDuration - secondsLeft;
            AppGlobals.MatchHistory.Add($"[{outcome}] Czas: {timeTaken}s, Punkty: {matchScore}");

            MessageBox.Show(msgText, "Podsumowanie", MessageBoxButtons.OK, isVictor ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            this.Close();
        }
    }
}