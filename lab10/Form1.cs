using CsvHelper;
using CsvHelper.Configuration;
using Newtonsoft.Json;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace lab10
{
    public partial class Form1 : Form
    {
        private List<Fasta> _fastaRecords = new List<Fasta>();

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonOpenFiles_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Multiselect = true;
                ofd.Filter = "Pliki FASTA|*.fasta;*.fa|Wszystkie pliki|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _fastaRecords.Clear();

                    foreach (var file in ofd.FileNames)
                    {
                        LoadSingleFile(file);
                    }

                    RefreshUI();
                }
            }
        }

        private void LoadSingleFile(string path)
        {
            Fasta activeRecord = null;
            StringBuilder dnaBuilder = new StringBuilder();

            var allLines = File.ReadLines(path).ToList();

            if (allLines.Count == 0 || (!allLines[0].TrimStart().StartsWith(">") && !string.IsNullOrWhiteSpace(allLines[0])))
            {
                MessageBox.Show($"Wybrany plik ({Path.GetFileName(path)}) nie jest w formacie FASTA.", "Ostrzeżenie", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            foreach (var rawLine in allLines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line)) continue;

                if (line.StartsWith(">"))
                {
                    if (activeRecord != null)
                    {
                        activeRecord.DnaString = dnaBuilder.ToString().ToUpper();
                        _fastaRecords.Add(activeRecord);
                    }

                    activeRecord = new Fasta { Title = line.Substring(1).Trim() };
                    dnaBuilder.Clear();
                }
                else
                {
                    dnaBuilder.Append(line);
                }
            }

            if (activeRecord != null)
            {
                activeRecord.DnaString = dnaBuilder.ToString().ToUpper();
                _fastaRecords.Add(activeRecord);
            }
        }

        private void RefreshUI()
        {
            listBoxFasta.DataSource = null;
            listBoxFasta.DataSource = _fastaRecords;
            listBoxFasta.DisplayMember = "UIRepresentation";

            RenderGraph();
        }

        private void listBoxFasta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxFasta.SelectedItem is Fasta selectedItem)
            {
                textBoxInfo.Text = $"--- DANE SEKWENCJI ---\r\n" +
                                   $"ID:        {selectedItem.Title}\r\n" +
                                   $"Rozmiar:   {selectedItem.TotalLength}\r\n" +
                                   $"Kodony:    {selectedItem.Codons}\r\n" +
                                   $"GC Ratio:  {selectedItem.GC_Ratio:0.00}%\r\n" +
                                   $"Zasady:    A:{selectedItem.TotalA} T:{selectedItem.TotalT} G:{selectedItem.TotalG} C:{selectedItem.TotalC}\r\n" +
                                   $"\r\nPoczątek sekwencji:\r\n" +
                                   (selectedItem.DnaString.Length > 60 ? selectedItem.DnaString.Substring(0, 60) + "..." : selectedItem.DnaString);
            }
        }

        private void RenderGraph()
        {
            var model = new PlotModel { Title = "Rozkład długości sekwencji" };
            var bars = new BarSeries
            {
                LabelPlacement = LabelPlacement.Base,
                LabelFormatString = "{0}"
            };

            var yAxis = new CategoryAxis { Position = AxisPosition.Left };

            foreach (var record in _fastaRecords)
            {
                bars.Items.Add(new OxyPlot.Series.BarItem { Value = record.TotalLength });
                string shortName = record.Title.Length > 12 ? record.Title.Substring(0, 12) + "..." : record.Title;
                yAxis.Labels.Add(shortName);
            }

            model.Series.Add(bars);
            model.Axes.Add(yAxis);

            chartView.Model = model;
        }

        private void buttonCsv_Click(object sender, EventArgs e)
        {
            if (!_fastaRecords.Any()) return;

            using (SaveFileDialog dialog = new SaveFileDialog { Filter = "Plik CSV (*.csv)|*.csv" })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    using (var sw = new StreamWriter(dialog.FileName))
                    using (var csvWriter = new CsvWriter(sw, CultureInfo.InvariantCulture))
                    {
                        csvWriter.WriteRecords(_fastaRecords);
                    }
                    MessageBox.Show("Zapisano dane w formacie CSV.", "Informacja");
                }
            }
        }

        private void buttonJson_Click(object sender, EventArgs e)
        {
            if (!_fastaRecords.Any()) return;

            using (SaveFileDialog dialog = new SaveFileDialog { Filter = "Plik JSON (*.json)|*.json" })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string data = JsonConvert.SerializeObject(_fastaRecords, Newtonsoft.Json.Formatting.Indented);
                    File.WriteAllText(dialog.FileName, data);
                    MessageBox.Show("Zapisano dane w formacie JSON.", "Informacja");
                }
            }
        }
    }
}