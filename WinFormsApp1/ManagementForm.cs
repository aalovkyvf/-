using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ManagementForm : Form
    {
        public ManagementForm()
        {
            InitializeComponent();
            ZagruzitDannye();
        }

        private void ZagruzitDannye()
        {
            viborTablici.SelectedIndex = 0;
            ZagruzitSotrudnikov();
        }

        private void ViborTablici_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (viborTablici.SelectedIndex)
            {
                case 0: knopkaRedaktirovat.Enabled = true; ZagruzitSotrudnikov(); break;
                case 1: knopkaRedaktirovat.Enabled = true; ZagruzitOtdeli(); break;
                case 2: knopkaRedaktirovat.Enabled = true; ZagruzitDolzhnosti(); break;
                case 3: knopkaRedaktirovat.Enabled = true; ZagruzitVakansii(); break;
                case 4: 
                    ZagruzitKadrovieIzmeneniya();
                    knopkaRedaktirovat.Enabled = false;
                    break;
            }
        }

        private void ZagruzitSotrudnikov()
        {
            string zapros = "SELECT * FROM Sotrudnik";
            tablicaDannih.DataSource = PomoshchnikBD.VypolnitZapros(zapros);
        }

        private void ZagruzitOtdeli()
        {
            string zapros = "SELECT * FROM Otdel";
            tablicaDannih.DataSource = PomoshchnikBD.VypolnitZapros(zapros);
        }

        private void ZagruzitDolzhnosti()
        {
            string zapros = "SELECT * FROM Dolzhnost";
            tablicaDannih.DataSource = PomoshchnikBD.VypolnitZapros(zapros);
        }

        private void ZagruzitVakansii()
        {
            string zapros = @"SELECT v.id, d.opisanie as Dolzhnost, o.nazvanie as Otdel, v.status 
                            FROM Vakansiya v 
                            JOIN Dolzhnost d ON v.kod_dolzhnosti = d.kod_dolzhnosti 
                            JOIN Otdel o ON v.nomer_otdela = o.nomer_otdela";
            tablicaDannih.DataSource = PomoshchnikBD.VypolnitZapros(zapros);
        }

        private void ZagruzitKadrovieIzmeneniya()
        {
            string zapros = @"SELECT k.nomer_prikaza, s.imya || ' ' || s.familiya as Sotrudnik, 
                            d.opisanie as Dolzhnost, o.nazvanie as Otdel, k.tip, k.data
                            FROM KadrovyeIzmeneniya k
                            JOIN Sotrudnik s ON k.id_sotrudnika = s.id
                            JOIN Dolzhnost d ON k.kod_dolzhnosti = d.kod_dolzhnosti
                            JOIN Otdel o ON k.nomer_otdela = o.nomer_otdela";
            tablicaDannih.DataSource = PomoshchnikBD.VypolnitZapros(zapros);
        }

        private void KnopkaDobavit_Click(object sender, EventArgs e)
        {
            try
            {
                var formaRedaktirovaniya = new FormaRedaktirovaniya(viborTablici.SelectedItem.ToString(), null);
                formaRedaktirovaniya.FormClosedEvent += (s, args) => {
                    KnopkaObnovit_Click(sender, e);
                };
                if (formaRedaktirovaniya.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Данные успешно добавлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KnopkaRedaktirovat_Click(object sender, EventArgs e)
        {
            try
            {
                if (tablicaDannih.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите запись для редактирования!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var formaRedaktirovaniya = new FormaRedaktirovaniya(viborTablici.SelectedItem.ToString(), tablicaDannih.SelectedRows[0]);
                formaRedaktirovaniya.FormClosedEvent += (s, args) => {
                    KnopkaObnovit_Click(sender, e);
                };
                if (formaRedaktirovaniya.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Данные успешно изменены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KnopkaUdalit_Click(object sender, EventArgs e)
        {
            if (tablicaDannih.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Удалить запись?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var stroka = tablicaDannih.SelectedRows[0];
                    string tablica = PoluchitNazvanieTablici();
                    string idStolbec = PoluchitIDStolbca();
                    string zapros = $"DELETE FROM {tablica} WHERE {idStolbec} = @id";

                    PomoshchnikBD.VypolnitNezapros(zapros, new[] {
                        new SQLiteParameter("@id", stroka.Cells[0].Value)
                    });
                    KnopkaObnovit_Click(sender, e);
                }
            }
        }

        private void KnopkaObnovit_Click(object sender, EventArgs e)
        {
            ViborTablici_SelectedIndexChanged(sender, e);
        }

        private string PoluchitNazvanieTablici()
        {
            switch (viborTablici.SelectedIndex)
            {
                case 0: return "Sotrudnik";
                case 1: return "Otdel";
                case 2: return "Dolzhnost";
                case 3: return "Vakansiya";
                case 4: return "KadrovyeIzmeneniya";
                default: return "";
            }
        }

        private string PoluchitIDStolbca()
        {
            switch (viborTablici.SelectedIndex)
            {
                case 0: return "id";
                case 1: return "nomer_otdela";
                case 2: return "kod_dolzhnosti";
                case 3: return "id";
                case 4: return "nomer_prikaza";
                default: return "id";
            }
        }
    }
}