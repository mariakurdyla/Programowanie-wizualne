using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace lab7;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public void BtnRunAnalysis_Click(object sender, RoutedEventArgs e)
    {
        string rawData = TxtSequenceInput.Text ?? string.Empty;
        string cleanDna = rawData.ToUpper().Replace(" ", "").Replace("\r\n", "").Replace("\n", "");

        if (string.IsNullOrWhiteSpace(cleanDna) || cleanDna.Length < 4)
        {
            TxtAnalysisOutput.Text = "Błąd: Wprowadzono zbyt krótką lub pustą sekwencję.";
            return;
        }

        var kmerFrequencies = new Dictionary<string, int>();

        for (int idx = 0; idx < cleanDna.Length - 3; idx++)
        {
            string kmer = cleanDna.Substring(idx, 4);

            bool isDnaValid = kmer.All(nucleotide => "ACGT".Contains(nucleotide));

            if (isDnaValid)
            {
                if (!kmerFrequencies.TryAdd(kmer, 1))
                {
                    kmerFrequencies[kmer]++;
                }
            }
        }

        if (kmerFrequencies.Count == 0)
        {
            TxtAnalysisOutput.Text = "Nie zidentyfikowano żadnych poprawnych k-merów (ACGT).";
            return;
        }

        StringBuilder reportBuilder = new StringBuilder();

        var sortedResults = kmerFrequencies.OrderByDescending(pair => pair.Value);

        foreach (var item in sortedResults)
        {
            reportBuilder.AppendLine($"Sekwencja {item.Key} wystąpiła: {item.Value} raz(y)");
        }

        TxtAnalysisOutput.Text = reportBuilder.ToString();
    }
}