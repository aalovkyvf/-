using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace WinFormsApp1
{
    public class PomoshchnikBD
    {
        private static string strokaPodklyucheniya = "Data Source=personnel.db;Version=3;";

        public static void SozdatBazu()
        {
            if (!File.Exists("personnel.db"))
            {
                SQLiteConnection.CreateFile("personnel.db");
            }

            using (var podklyuchenie = new SQLiteConnection(strokaPodklyucheniya))
            {
                podklyuchenie.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS Otdel (
                        nomer_otdela INTEGER PRIMARY KEY,
                        nazvanie VARCHAR(100) NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Dolzhnost (
                        kod_dolzhnosti INTEGER PRIMARY KEY,
                        zarplata INTEGER NOT NULL,
                        opisanie TEXT,
                        nomer_otdela INTEGER,
                        FOREIGN KEY (nomer_otdela) REFERENCES Otdel(nomer_otdela)
                    );

                    CREATE TABLE IF NOT EXISTS Sotrudnik (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        imya VARCHAR(50) NOT NULL,
                        familiya VARCHAR(50) NOT NULL,
                        obrazovanie VARCHAR(100),
                        kontakty VARCHAR(200)
                    );

                    CREATE TABLE IF NOT EXISTS Vakansiya (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        kod_dolzhnosti INTEGER,
                        nomer_otdela INTEGER,
                        status TEXT DEFAULT 'OPEN',
                        FOREIGN KEY (kod_dolzhnosti) REFERENCES Dolzhnost(kod_dolzhnosti),
                        FOREIGN KEY (nomer_otdela) REFERENCES Otdel(nomer_otdela)
                    );

                    CREATE TABLE IF NOT EXISTS KadrovyeIzmeneniya (
                        nomer_prikaza INTEGER PRIMARY KEY AUTOINCREMENT,
                        id_sotrudnika INTEGER,
                        kod_dolzhnosti INTEGER,
                        nomer_otdela INTEGER,
                        tip TEXT,
                        data DATETIME DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (id_sotrudnika) REFERENCES Sotrudnik(id),
                        FOREIGN KEY (kod_dolzhnosti) REFERENCES Dolzhnost(kod_dolzhnosti),
                        FOREIGN KEY (nomer_otdela) REFERENCES Otdel(nomer_otdela)
                    );
                            ";

                using (var komanda = new SQLiteCommand(sql, podklyuchenie))
                {
                    komanda.ExecuteNonQuery();
                }
            }
        }
        public static SQLiteConnection PoluchitPodklyuchenie()
        {
            return new SQLiteConnection(strokaPodklyucheniya);
        }

        public static DataTable VypolnitZapros(string zapros, SQLiteParameter[] parametri = null)
        {
            using (var podklyuchenie = PoluchitPodklyuchenie())
            {
                podklyuchenie.Open();
                using (var komanda = new SQLiteCommand(zapros, podklyuchenie))
                {
                    if (parametri != null)
                        komanda.Parameters.AddRange(parametri);

                    using (var adapter = new SQLiteDataAdapter(komanda))
                    {
                        var tablica = new DataTable();
                        adapter.Fill(tablica);
                        return tablica;
                    }
                }
            }
        }

        public static int VypolnitNezapros(string zapros, SQLiteParameter[] parametri = null)
        {
            using (var podklyuchenie = PoluchitPodklyuchenie())
            {
                podklyuchenie.Open();
                using (var komanda = new SQLiteCommand(zapros, podklyuchenie))
                {
                    if (parametri != null)
                        komanda.Parameters.AddRange(parametri);
                    return komanda.ExecuteNonQuery();
                }
            }
        }
    }
}