using System;
using System.Windows.Forms;
using MathLibrary;

namespace lab1
{
    public partial class Form1 : Form
    {
        private Calculator _calculator = new Calculator();

        public Form1()
        {
            InitializeComponent();
        }

        private bool TryGetNumbers(out double n1, out double n2)
        {
            n1 = 0;
            n2 = 0;
            if (double.TryParse(txtNumber1.Text, out n1) && double.TryParse(txtNumber2.Text, out n2))
            {
                return true;
            }
            MessageBox.Show("Wpisz poprawne liczby.", "Błąd formatu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                lblResult.Text = $"Wynik: {_calculator.Add(a, b)}";
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                lblResult.Text = $"Wynik: {_calculator.Subtract(a, b)}";
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                lblResult.Text = $"Wynik: {_calculator.Multiply(a, b)}";
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
            {
                try
                {
                    lblResult.Text = $"Wynik: {_calculator.Divide(a, b)}";
                }
                catch (DivideByZeroException ex)
                {
                    MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}