using System;
using System.Drawing;
using System.Windows.Forms;

namespace lab4
{
    public partial class Form1 : Form
    {
        private Bitmap currentImage;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Pliki BMP (*.bmp)|*.bmp|Wszystkie pliki (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    currentImage = new Bitmap(ofd.FileName);
                    pictureBoxImage.Image = currentImage;
                    pictureBoxImage.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

    }
}