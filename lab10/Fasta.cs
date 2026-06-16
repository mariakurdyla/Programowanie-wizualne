using System.Linq;

namespace lab10
{
    public class Fasta
    {
        public string Title { get; set; } = string.Empty;
        public string DnaString { get; set; } = string.Empty;

        public int TotalLength => DnaString.Length;
        public int Codons => TotalLength / 3;

        public int TotalA => DnaString.Count(x => x == 'A');
        public int TotalT => DnaString.Count(x => x == 'T');
        public int TotalG => DnaString.Count(x => x == 'G');
        public int TotalC => DnaString.Count(x => x == 'C');

        public double GC_Ratio => TotalLength == 0 ? 0.0 : ((TotalG + TotalC) / (double)TotalLength) * 100.0;

        public string UIRepresentation => $"{Title} [{TotalLength} bp]";
    }
}