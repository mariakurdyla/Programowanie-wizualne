using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Xml.Serialization;

namespace lab3
{
    public partial class Form1 : Form
    {
        private DataTable dataTable;
        private int nextId = 1;

        public Form1()
        {
            InitializeComponent();
            InicjalizujTabele();
        }

        private void InicjalizujTabele()
        {
            dataTable = new DataTable();
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("Imię", typeof(string));
            dataTable.Columns.Add("Nazwisko", typeof(string));
            dataTable.Columns.Add("Wiek", typeof(int));
            dataTable.Columns.Add("Stanowisko", typeof(string));

            dataGridView1.DataSource = dataTable;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            FormDodaj formDodaj = new FormDodaj(nextId);
            if (formDodaj.ShowDialog() == DialogResult.OK)
            {
                dataTable.Rows.Add(formDodaj.PracownikId, formDodaj.Imie, formDodaj.Nazwisko, formDodaj.Wiek, formDodaj.Stanowisko);
                nextId++;
            }
        }

        private void btnUsun_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        dataGridView1.Rows.Remove(row);
                    }
                }
            }
            else
            {
                MessageBox.Show("Wybierz wiersz do usunięcia", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnZapiszCsv_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Pliki CSV (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*";
            saveFileDialog1.Title = "Wybierz lokalizację zapisu pliku CSV";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK && saveFileDialog1.FileName != "")
            {
                ExportToCSV(dataGridView1, saveFileDialog1.FileName);
            }
        }

        private void btnOdczytajCsv_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Pliki CSV (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*";
            openFileDialog1.Title = "Wybierz plik CSV do wczytania";

            if (openFileDialog1.ShowDialog() == DialogResult.OK && openFileDialog1.FileName != "")
            {
                LoadCSVToDataGridView(openFileDialog1.FileName);
            }
        }

        private void ExportToCSV(DataGridView dataGridView, string filePath)
        {
            try
            {
                var headerValues = dataGridView.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText);
                string csvContent = string.Join(",", headerValues) + Environment.NewLine;

                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        var cellValues = row.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString() ?? "");
                        csvContent += string.Join(",", cellValues) + Environment.NewLine;
                    }
                }

                File.WriteAllText(filePath, csvContent);
                MessageBox.Show("Pomyślnie zapisano plik CSV.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas zapisu: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCSVToDataGridView(string filePath)
        {
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Plik CSV nie istnieje.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(filePath);
                if (lines.Length == 0) return;

                DataTable newTable = new DataTable();

                string[] headers = lines[0].Split(',');
                foreach (string header in headers)
                {
                    newTable.Columns.Add(header);
                }

                int maxId = 0;

                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;

                    string[] values = lines[i].Split(',');
                    newTable.Rows.Add(values);

                    if (values.Length > 0 && int.TryParse(values[0], out int currentId))
                    {
                        if (currentId > maxId) maxId = currentId;
                    }
                }

                dataTable = newTable;
                dataGridView1.DataSource = dataTable;
                nextId = maxId + 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas odczytu: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private System.Collections.Generic.List<Osoba> PobierzOsobyZTabeli()
        {
            var lista = new System.Collections.Generic.List<Osoba>();
            foreach (DataRow row in dataTable.Rows)
            {
                lista.Add(new Osoba(
                    Convert.ToInt32(row["ID"]),
                    row["Imię"].ToString(),
                    row["Nazwisko"].ToString(),
                    Convert.ToInt32(row["Wiek"]),
                    row["Stanowisko"].ToString()
                ));
            }
            return lista;
        }

        private void WczytajDoTabeli(System.Collections.Generic.List<Osoba> osoby)
        {
            dataTable.Rows.Clear();
            int maxId = 0;
            foreach (var o in osoby)
            {
                dataTable.Rows.Add(o.ID, o.Imie, o.Nazwisko, o.Wiek, o.Stanowisko);
                if (o.ID > maxId) maxId = o.ID;
            }
            nextId = maxId + 1;
        }

        private void btnZapiszXml_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Plik XML (*.xml)|*.xml", Title = "Zapisz do XML" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var osoby = PobierzOsobyZTabeli();
                XmlSerializer serializer = new XmlSerializer(typeof(System.Collections.Generic.List<Osoba>));
                using (TextWriter writer = new StreamWriter(sfd.FileName))
                {
                    serializer.Serialize(writer, osoby);
                }
                MessageBox.Show("Zapisano pomyślnie do pliku XML.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnOdczytajXml_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Plik XML (*.xml)|*.xml", Title = "Odczytaj z XML" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                XmlSerializer serializer = new XmlSerializer(typeof(System.Collections.Generic.List<Osoba>));
                using (TextReader reader = new StreamReader(ofd.FileName))
                {
                    var osoby = (System.Collections.Generic.List<Osoba>)serializer.Deserialize(reader);
                    WczytajDoTabeli(osoby);
                }
                MessageBox.Show("Wczytano pomyślnie z pliku XML.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}