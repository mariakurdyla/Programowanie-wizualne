using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;

namespace lab9
{
    public partial class Form1 : Form
    {
        private readonly string dbPath = "BazaWnioskow.db";

        private string GetConnectionString()
        {
            return $"Data Source={dbPath};Version=3;";
        }

        public Form1()
        {
            InitializeComponent();
            SetupDatabase();
        }

        private void SetupDatabase()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
            }

            try
            {
                using (var conn = new SQLiteConnection(GetConnectionString()))
                {
                    conn.Open();
                    string sqlQuery = @"
                        CREATE TABLE IF NOT EXISTS WniosekEgzamin (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Indeks TEXT,
                            Student TEXT,
                            Semestr TEXT,
                            Rok TEXT,
                            Kierunek TEXT,
                            Stopien TEXT,
                            DataZlozenia TEXT,
                            NazwaPrzedmiotu TEXT,
                            Prowadzacy TEXT,
                            IloscPunktow TEXT,
                            Powod TEXT,
                            Stanowisko TEXT,
                            CzlonekKomisji1 TEXT,
                            CzlonekKomisji2 TEXT,
                            CzlonekKomisji3 TEXT
                        )";

                    using (var cmd = new SQLiteCommand(sqlQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Wystąpił błąd podczas inicjalizacji bazy: " + ex.Message);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SQLiteConnection(GetConnectionString()))
                {
                    string insertSql = @"INSERT INTO WniosekEgzamin 
                                   (Indeks, Student, Semestr, Rok, Kierunek, Stopien, 
                                    DataZlozenia, NazwaPrzedmiotu, Prowadzacy, IloscPunktow, 
                                    Powod, Stanowisko, CzlonekKomisji1, CzlonekKomisji2, CzlonekKomisji3) 
                                   VALUES 
                                   (@indeks, @student, @sem, @rok, @kierunek, @stopien, 
                                    @data, @przedmiot, @prowadzacy, @punkty, 
                                    @powod, @stanowisko, @kom1, @kom2, @kom3)";

                    using (var cmd = new SQLiteCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@indeks", tbIndeks.Text);
                        cmd.Parameters.AddWithValue("@student", tbStudent.Text);
                        cmd.Parameters.AddWithValue("@sem", tbSemestr.Text);
                        cmd.Parameters.AddWithValue("@rok", tbRok.Text);
                        cmd.Parameters.AddWithValue("@kierunek", tbKierunek.Text);
                        cmd.Parameters.AddWithValue("@stopien", tbStopien.Text);
                        cmd.Parameters.AddWithValue("@data", tbData.Text);
                        cmd.Parameters.AddWithValue("@przedmiot", tbPrzedmiot.Text);
                        cmd.Parameters.AddWithValue("@prowadzacy", tbProwadzacy.Text);
                        cmd.Parameters.AddWithValue("@punkty", tbPunkty.Text);
                        cmd.Parameters.AddWithValue("@powod", tbPowod.Text);
                        cmd.Parameters.AddWithValue("@stanowisko", tbDecyzja.Text);
                        cmd.Parameters.AddWithValue("@kom1", tbKomisja1.Text);
                        cmd.Parameters.AddWithValue("@kom2", tbKomisja2.Text);
                        cmd.Parameters.AddWithValue("@kom3", tbKomisja3.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Pomyślnie dodano wniosek do bazy.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearAllInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd zapisu danych: " + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SQLiteConnection(GetConnectionString()))
                {
                    string selectSql = "SELECT * FROM WniosekEgzamin";
                    using (var adapter = new SQLiteDataAdapter(selectSql, conn))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridWnioski.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie można wczytać danych: " + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearAllInputs()
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Text = string.Empty;
                }
            }
        }

        private void lblProwadzacy_Click(object sender, EventArgs e)
        {

        }
    }
}