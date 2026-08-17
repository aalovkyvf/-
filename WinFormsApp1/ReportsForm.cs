using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            
        }

        private void ViborOtcheta_SelectedIndexChanged(object sender, EventArgs e)
        {
            viborParametra.DataSource = null;
            viborParametra.Items.Clear();
            viborParametra.Visible = true;

            switch (viborOtcheta.SelectedIndex)
            {
                case 0:
                    ZagruzitOtdeliVCombo();
                    break;
                case 1:
                case 2:
                case 3:
                    viborParametra.Visible = false;
                    break;
                case 4:
                    viborParametra.Items.AddRange(new string[] { "Прием", "Перевод", "Повышение", "Увольнение" });
                    break;
                case 5: 
                    ZagruzitSotrudnikovVCombo();
                    break;
            }
        }

        private void ZagruzitOtdeliVCombo()
        {
            var otdeli = PomoshchnikBD.VypolnitZapros("SELECT nomer_otdela, nazvanie FROM Otdel");
            viborParametra.DisplayMember = "nazvanie";
            viborParametra.ValueMember = "nomer_otdela";
            viborParametra.DataSource = otdeli;
            if (otdeli.Rows.Count > 0)
            {
                viborParametra.SelectedIndex = 0;
            }
        }

        private void KnopkaGenerirovat_Click(object sender, EventArgs e)
        {
            if (viborOtcheta.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите тип отчета", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DataTable dannyeOtcheta = null;

                switch (viborOtcheta.SelectedIndex)
                {
                    case 0: 
                        if (viborParametra.SelectedValue == null || viborParametra.SelectedValue == DBNull.Value)
                        {
                            MessageBox.Show("Выберите отдел", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        long nomerOtdela = Convert.ToInt64(viborParametra.SelectedValue);
                        dannyeOtcheta = PoluchitSotrudnikovPoOtdelu(nomerOtdela);
                        break;
                    case 1: 
                        dannyeOtcheta = PoluchitSotrudnikovSVisshimObrazovaniem();
                        break;
                    case 2: 
                        dannyeOtcheta = PoluchitOtkritieVakansii();
                        break;
                    case 3:
                        dannyeOtcheta = PoluchitVsehSotrudnikov();
                        break;
                    case 4:
                        if (viborParametra.SelectedItem == null)
                        {
                            MessageBox.Show("Выберите тип изменения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        dannyeOtcheta = PoluchitKadrovieIzmeneniyaPoTipu(viborParametra.SelectedItem.ToString());
                        break;
                    case 5: 
                        if (viborParametra.SelectedValue == null || viborParametra.SelectedValue == DBNull.Value)
                        {
                            MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        long idSotrudnika = Convert.ToInt64(viborParametra.SelectedValue);
                        dannyeOtcheta = PoluchitInfoOSotrudnike(idSotrudnika);
                        break;
                }

                tablicaOtcheta.DataSource = dannyeOtcheta;

                if (dannyeOtcheta != null && dannyeOtcheta.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных по выбранным критериям", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable PoluchitSotrudnikovPoOtdelu(long nomerOtdela)
        {
            string zapros = @"
                SELECT s.id, s.imya || ' ' || s.familiya as 'ФИО', 
                       s.obrazovanie, s.kontakty, o.nazvanie as 'Отдел',
                       d.opisanie as 'Должность'
                FROM Sotrudnik s
                JOIN (
                    SELECT k.id_sotrudnika, k.kod_dolzhnosti, k.nomer_otdela, k.tip
                    FROM KadrovyeIzmeneniya k
                    WHERE k.data = (
                        SELECT MAX(k2.data) 
                        FROM KadrovyeIzmeneniya k2 
                        WHERE k2.id_sotrudnika = k.id_sotrudnika
                    )
                ) k ON s.id = k.id_sotrudnika
                JOIN Otdel o ON k.nomer_otdela = o.nomer_otdela
                JOIN Dolzhnost d ON k.kod_dolzhnosti = d.kod_dolzhnosti
                WHERE k.nomer_otdela = @otdel 
                AND k.tip != 'Увольнение'
                GROUP BY s.id, s.imya, s.familiya, s.obrazovanie, s.kontakty, o.nazvanie, d.opisanie";

            return PomoshchnikBD.VypolnitZapros(zapros, new[] {
        new SQLiteParameter("@otdel", nomerOtdela)
    });
        }

        private DataTable PoluchitSotrudnikovSVisshimObrazovaniem()
        {
            string zapros = @"
                SELECT s.id, s.imya || ' ' || s.familiya as 'ФИО', 
                       s.obrazovanie, s.kontakty
                FROM Sotrudnik s
                WHERE LOWER(s.obrazovanie) LIKE '%Высшее%'
                   OR LOWER(s.obrazovanie) LIKE '%кандидат'
                   OR LOWER(s.obrazovanie) LIKE '%специалист%'
                   OR LOWER(s.obrazovanie) LIKE '%академия%'
                   OR LOWER(s.obrazovanie) LIKE '%институт%'";

            return PomoshchnikBD.VypolnitZapros(zapros);
        }

        private DataTable PoluchitOtkritieVakansii()
        {
            string zapros = @"
                SELECT v.id, d.opisanie as 'Должность', o.nazvanie as 'Отдел', 
                       d.zarplata, v.status as 'Статус'
                FROM Vakansiya v
                JOIN Dolzhnost d ON v.kod_dolzhnosti = d.kod_dolzhnosti
                JOIN Otdel o ON v.nomer_otdela = o.nomer_otdela
                WHERE v.status = 'OPEN'";

            return PomoshchnikBD.VypolnitZapros(zapros);
        }

        private DataTable PoluchitVsehSotrudnikov()
        {
            string zapros = @"
                SELECT DISTINCT s.id, s.imya || ' ' || s.familiya as 'ФИО', 
                       s.obrazovanie, s.kontakty,
                       d.opisanie as 'Должность', o.nazvanie as 'Отдел',
                       CASE 
                           WHEN EXISTS (SELECT 1 FROM KadrovyeIzmeneniya k WHERE k.id_sotrudnika = s.id AND k.tip = 'Увольнение')
                           THEN 'Уволен'
                           ELSE 'Работает'
                       END as 'Статус'
                FROM Sotrudnik s
                LEFT JOIN (
                    SELECT k.id_sotrudnika, k.kod_dolzhnosti, k.nomer_otdela
                    FROM KadrovyeIzmeneniya k
                    WHERE k.data = (
                        SELECT MAX(k2.data) 
                        FROM KadrovyeIzmeneniya k2 
                        WHERE k2.id_sotrudnika = k.id_sotrudnika
                    )
                ) k ON s.id = k.id_sotrudnika
                LEFT JOIN Dolzhnost d ON k.kod_dolzhnosti = d.kod_dolzhnosti
                LEFT JOIN Otdel o ON k.nomer_otdela = o.nomer_otdela
                WHERE NOT EXISTS (SELECT 1 FROM KadrovyeIzmeneniya k WHERE k.id_sotrudnika = s.id AND k.tip = 'Увольнение')
                ORDER BY s.familiya, s.imya";

            return PomoshchnikBD.VypolnitZapros(zapros);
        }

        private DataTable PoluchitKadrovieIzmeneniyaPoTipu(string tipIzmeneniya)
        {
            string zapros = @"
                SELECT k.nomer_prikaza, s.imya || ' ' || s.familiya as 'Сотрудник',
                       d.opisanie as 'Должность', o.nazvanie as 'Отдел',
                       k.tip as 'Тип', k.data as 'Дата'
                FROM KadrovyeIzmeneniya k
                JOIN Sotrudnik s ON k.id_sotrudnika = s.id
                JOIN Dolzhnost d ON k.kod_dolzhnosti = d.kod_dolzhnosti
                JOIN Otdel o ON k.nomer_otdela = o.nomer_otdela
                WHERE k.tip = @tip
                ORDER BY k.data DESC";

            return PomoshchnikBD.VypolnitZapros(zapros, new[] {
                new SQLiteParameter("@tip", tipIzmeneniya)
            });
        }
        private void ZagruzitSotrudnikovVCombo()
        {
            var sotrudniki = PomoshchnikBD.VypolnitZapros("SELECT id, imya || ' ' || familiya as FIO FROM Sotrudnik");
            viborParametra.DisplayMember = "FIO";
            viborParametra.ValueMember = "id";
            viborParametra.DataSource = sotrudniki;
            if (sotrudniki.Rows.Count > 0)
            {
                viborParametra.SelectedIndex = 0;
            }
        }
        private DataTable PoluchitInfoOSotrudnike(long idSotrudnika)
        {
            string zapros = @"
                SELECT 
                    'Информация о сотруднике' as Тип, 
                    s.id, s.imya || ' ' || s.familiya as ФИО, 
                    s.obrazovanie as Образование, s.kontakty as Контакты,
                    NULL as Должность, NULL as Отдел, 
                    NULL as Тип_изменения, NULL as Дата_изменения
                FROM Sotrudnik s
                WHERE s.id = @id

                UNION ALL

                SELECT 
                    'Кадровое изменение' as Тип, 
                    s.id, s.imya || ' ' || s.familiya as ФИО, 
                    NULL as Образование, NULL as Контакты,
                    d.opisanie as Должность, o.nazvanie as Отдел,
                    k.tip as Тип_изменения, k.data as Дата_изменения
                FROM KadrovyeIzmeneniya k
                JOIN Sotrudnik s ON k.id_sotrudnika = s.id
                LEFT JOIN Dolzhnost d ON k.kod_dolzhnosti = d.kod_dolzhnosti
                LEFT JOIN Otdel o ON k.nomer_otdela = o.nomer_otdela
                WHERE s.id = @id
                ORDER BY Тип DESC, Дата_изменения DESC";

            return PomoshchnikBD.VypolnitZapros(zapros, new[] {
            new SQLiteParameter("@id", idSotrudnika)
        });
        }
    }
}