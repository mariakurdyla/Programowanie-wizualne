using System;
using System.Windows.Forms;

namespace lab6
{
    public partial class Settings : Form
    {
        public Settings()
        {
            InitializeComponent();
            FetchCurrentConfig();
        }

        private void FetchCurrentConfig()
        {
            valX.Value = AppGlobals.GridWidth;
            valY.Value = AppGlobals.GridHeight;
            valHyrax.Value = AppGlobals.CountHyrax;
            valRaccoon.Value = AppGlobals.CountRaccoon;
            valCroc.Value = AppGlobals.CountCroc;
            valTime.Value = AppGlobals.GameDuration;
        }

        private void confirmBtn_Click(object sender, EventArgs e)
        {
            AppGlobals.GridWidth = (int)valX.Value;
            AppGlobals.GridHeight = (int)valY.Value;
            AppGlobals.CountHyrax = (int)valHyrax.Value;
            AppGlobals.CountRaccoon = (int)valRaccoon.Value;
            AppGlobals.CountCroc = (int)valCroc.Value;
            AppGlobals.GameDuration = (int)valTime.Value;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}