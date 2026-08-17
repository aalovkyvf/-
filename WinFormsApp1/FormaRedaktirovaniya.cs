using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class FormaRedaktirovaniya : Form
    {
        private string tipTablici;
        private DataGridViewRow redaktiruemayaStroka;
        private bool etoRedaktirovanie;
        public event EventHandler FormClosedEvent;

        public FormaRedaktirovaniya(string tipTablici, DataGridViewRow stroka)
        {
            this.tipTablici = tipTablici;
            this.redaktiruemayaStroka = stroka;
            this.etoRedaktirovanie = stroka != null;
            NastroitFormu();
        }

        private void NastroitFormu()
        {
            Controls.Clear();
            int y = 20;

            switch (tipTablici)
            {
                case "Сотрудники":
                    NastroitFormuSotrudnika(y);
                    break;
                case "Отделы":
                    NastroitFormuOtdela(y);
                    break;
                case "Должности":
                    NastroitFormuDolzhnosti(y);
                    break;
                case "Вакансии":
                    NastroitFormuVakansii(y);
                    break;
                case "Кадровые изменения":
                    NastroitFormuKadrovihIzmeneniy(y);
                    break;
            }

            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Text = etoRedaktirovanie ? "Редактирование" : "Добавление";

            var knopkaSohranit = new Button
            {
                Text = "Сохранить",
                Location = new System.Drawing.Point(50, 250),
                Size = new System.Drawing.Size(100, 30)
            };
            knopkaSohranit.Click += KnopkaSohranit_Click;
            Controls.Add(knopkaSohranit);

            var knopkaOtmena = new Button
            {
                Text = "Отмена",
                Location = new System.Drawing.Point(250, 250),
                Size = new System.Drawing.Size(100, 30),
                DialogResult = DialogResult.Cancel
            };
            Controls.Add(knopkaOtmena);
        }

        private void NastroitFormuSotrudnika(int y)
        {
            DobavitPoleVvoda("txtImya", "Имя:", y, etoRedaktirovanie ? redaktiruemayaStroka.Cells["imya"].Value?.ToString() : "");
            DobavitPoleVvoda("txtFamiliya", "Фамилия:", y + 35, etoRedaktirovanie ? redaktiruemayaStroka.Cells["familiya"].Value?.ToString() : "");
            DobavitPoleVvoda("txtObrazovanie", "Образование:", y + 70, etoRedaktirovanie ? redaktiruemayaStroka.Cells["obrazovanie"].Value?.ToString() : "");
            DobavitPoleVvoda("txtKontakty", "Контакты:", y + 105, etoRedaktirovanie ? redaktiruemayaStroka.Cells["kontakty"].Value?.ToString() : "");
        }

        private void NastroitFormuOtdela(int y)
        {
            if (!etoRedaktirovanie)
                DobavitPoleVvoda("txtNomerOtdela", "Номер отдела:", y, "");
            DobavitPoleVvoda("txtNazvanie", "Название:", y + (etoRedaktirovanie ? 0 : 35),
                etoRedaktirovanie ? redaktiruemayaStroka.Cells["nazvanie"].Value?.ToString() : "");
        }

        private void NastroitFormuDolzhnosti(int y)
        {
            int offset = y;

            if (!etoRedaktirovanie)
            {
                DobavitPoleVvoda("txtKodDolzhnosti", "Код должности:", offset, "");
                offset += 35;
                DobavitViborIzSpiska("cmbOtdel", "Отдел:", offset, "Otdel", "nomer_otdela", "nazvanie");
                offset += 35;
            }

            DobavitPoleVvoda("txtZarplata", "Зарплата:", offset,
                etoRedaktirovanie ? redaktiruemayaStroka.Cells["zarplata"].Value?.ToString() : "");
            offset += 35;

            DobavitPoleVvoda("txtOpisanie", "Описание:", offset,
                etoRedaktirovanie ? redaktiruemayaStroka.Cells["opisanie"].Value?.ToString() : "");
        }

        private void NastroitFormuVakansii(int y)
        {
            DobavitViborIzSpiska("cmbDolzhnost", "Должность:", y, "Dolzhnost", "kod_dolzhnosti", "opisanie");
            DobavitViborIzSpiska("cmbOtdel", "Отдел:", y + 35, "Otdel", "nomer_otdela", "nazvanie");
            DobavitViborIzSpiska("cmbStatus", "Статус:", y + 70, null, null, null, new[] { "OPEN", "CLOSED", "PENDING" });

            ((ComboBox)Controls["cmbOtdel"]).SelectedIndexChanged += (s, e) =>
            {
                int nomerOtdela = Convert.ToInt32(((ComboBox)s).SelectedValue);
                var cmbDolzhnost = Controls["cmbDolzhnost"] as ComboBox;
                var dannye = PomoshchnikBD.VypolnitZapros(
                    "SELECT kod_dolzhnosti, opisanie FROM Dolzhnost WHERE nomer_otdela = @otd",
                    new[] { new SQLiteParameter("@otd", nomerOtdela) });

                cmbDolzhnost.DataSource = dannye;
                cmbDolzhnost.DisplayMember = "opisanie";
                cmbDolzhnost.ValueMember = "kod_dolzhnosti";
            };
        }

        private void NastroitFormuKadrovihIzmeneniy(int y)
        {
            DobavitViborIzSpiska("cmbSotrudnik", "Сотрудник:", y, "Sotrudnik", "id", "imya || ' ' || familiya");
            DobavitViborIzSpiska("cmbDolzhnost", "Должность:", y + 35, "Dolzhnost", "kod_dolzhnosti", "opisanie");
            DobavitViborIzSpiska("cmbOtdel", "Отдел:", y + 70, "Otdel", "nomer_otdela", "nazvanie");
            DobavitViborIzSpiska("cmbTip", "Тип:", y + 105, null, null, null, new[] { "Прием", "Перевод", "Повышение", "Увольнение" });

            ((ComboBox)Controls["cmbOtdel"]).SelectedIndexChanged += (s, e) =>
            {
                int nomerOtdela = Convert.ToInt32(((ComboBox)s).SelectedValue);
                var cmbDolzhnost = Controls["cmbDolzhnost"] as ComboBox;
                var dannye = PomoshchnikBD.VypolnitZapros(
                    "SELECT kod_dolzhnosti, opisanie FROM Dolzhnost WHERE nomer_otdela = @otd",
                    new[] { new SQLiteParameter("@otd", nomerOtdela) });

                cmbDolzhnost.DataSource = dannye;
                cmbDolzhnost.DisplayMember = "opisanie";
                cmbDolzhnost.ValueMember = "kod_dolzhnosti";
            };
        }

        private void DobavitPoleVvoda(string name, string label, int y, string value)
        {
            var lbl = new Label
            {
                Text = label,
                Location = new System.Drawing.Point(20, y),
                Size = new System.Drawing.Size(100, 20)
            };
            Controls.Add(lbl);

            var txt = new TextBox
            {
                Name = name,
                Location = new System.Drawing.Point(130, y),
                Size = new System.Drawing.Size(200, 20),
                Text = value
            };
            Controls.Add(txt);
        }

        private void DobavitViborIzSpiska(string name, string label, int y, string tablica,
                                         string poleZnacheniya, string poleOtobrazheniya, string[] elementi = null)
        {
            var lbl = new Label
            {
                Text = label,
                Location = new System.Drawing.Point(20, y),
                Size = new System.Drawing.Size(100, 20)
            };
            Controls.Add(lbl);

            var cmb = new ComboBox
            {
                Name = name,
                Location = new System.Drawing.Point(130, y),
                Size = new System.Drawing.Size(200, 21),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            if (elementi != null)
            {
                cmb.Items.AddRange(elementi);
            }
            else if (tablica != null)
            {
                var dannye = PomoshchnikBD.VypolnitZapros($"SELECT {poleZnacheniya}, {poleOtobrazheniya} FROM {tablica}");
                cmb.DisplayMember = poleOtobrazheniya;
                cmb.ValueMember = poleZnacheniya;
                cmb.DataSource = dannye;
            }

            Controls.Add(cmb);
        }

        private void KnopkaSohranit_Click(object sender, EventArgs e)
        {
            try
            {
                switch (tipTablici)
                {
                    case "Сотрудники":
                        SohranitSotrudnika();
                        break;
                    case "Отделы":
                        SohranitOtdel();
                        break;
                    case "Должности":
                        SohranitDolzhnost();
                        break;
                    case "Вакансии":
                        SohranitVakansiyu();
                        break;
                    case "Кадровые изменения":
                        SohranitKadrovoeIzmenenie();
                        break;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SohranitSotrudnika()
        {
            var parametri = new[] {
                new SQLiteParameter("@imya", PoluchitZnachenieIzPole("txtImya")),
                new SQLiteParameter("@familiya", PoluchitZnachenieIzPole("txtFamiliya")),
                new SQLiteParameter("@obr", PoluchitZnachenieIzPole("txtObrazovanie")),
                new SQLiteParameter("@kont", PoluchitZnachenieIzPole("txtKontakty"))
            };

            var zapros = etoRedaktirovanie ?
                "UPDATE Sotrudnik SET imya=@imya, familiya=@familiya, obrazovanie=@obr, kontakty=@kont WHERE id=@id" :
                "INSERT INTO Sotrudnik (imya, familiya, obrazovanie, kontakty) VALUES (@imya, @familiya, @obr, @kont)";

            if (etoRedaktirovanie)
            {
                Array.Resize(ref parametri, parametri.Length + 1);
                parametri[parametri.Length - 1] = new SQLiteParameter("@id", redaktiruemayaStroka.Cells["id"].Value);
            }

            PomoshchnikBD.VypolnitNezapros(zapros, parametri);
        }

        private void SohranitOtdel()
        {
            var nazvanie = PoluchitZnachenieIzPole("txtNazvanie");

            if (etoRedaktirovanie)
            {
                PomoshchnikBD.VypolnitNezapros(
                    "UPDATE Otdel SET nazvanie=@nazv WHERE nomer_otdela=@nom",
                    new[] {
                        new SQLiteParameter("@nazv", nazvanie),
                        new SQLiteParameter("@nom", redaktiruemayaStroka.Cells["nomer_otdela"].Value)
                    });
            }
            else
            {
                PomoshchnikBD.VypolnitNezapros(
                    "INSERT INTO Otdel (nomer_otdela, nazvanie) VALUES (@nom, @nazv)",
                    new[] {
                        new SQLiteParameter("@nom", int.Parse(PoluchitZnachenieIzPole("txtNomerOtdela"))),
                        new SQLiteParameter("@nazv", nazvanie)
                    });
            }
        }

        private void SohranitDolzhnost()
        {
            var parametri = new[] {
                new SQLiteParameter("@zarplata", int.Parse(PoluchitZnachenieIzPole("txtZarplata"))),
                new SQLiteParameter("@opis", PoluchitZnachenieIzPole("txtOpisanie"))
            };

            var zapros = etoRedaktirovanie ?
                "UPDATE Dolzhnost SET zarplata=@zarplata, opisanie=@opis WHERE kod_dolzhnosti=@kod" :
                "INSERT INTO Dolzhnost (kod_dolzhnosti, zarplata, opisanie, nomer_otdela) VALUES (@kod, @zarplata, @opis, @otd)";

            if (etoRedaktirovanie)
            {
                Array.Resize(ref parametri, parametri.Length + 1);
                parametri[parametri.Length - 1] = new SQLiteParameter("@kod", redaktiruemayaStroka.Cells["kod_dolzhnosti"].Value);
            }
            else
            {
                Array.Resize(ref parametri, parametri.Length + 2);
                parametri[parametri.Length - 2] = new SQLiteParameter("@kod", int.Parse(PoluchitZnachenieIzPole("txtKodDolzhnosti")));
                parametri[parametri.Length - 1] = new SQLiteParameter("@otd", PoluchitZnachenieIzSpiska("cmbOtdel"));
            }

            PomoshchnikBD.VypolnitNezapros(zapros, parametri);
        }

        private void SohranitVakansiyu()
        {
            var parametri = new[] {
                new SQLiteParameter("@kod", PoluchitZnachenieIzSpiska("cmbDolzhnost")),
                new SQLiteParameter("@otd", PoluchitZnachenieIzSpiska("cmbOtdel")),
                new SQLiteParameter("@stat", PoluchitZnachenieIzSpiska("cmbStatus"))
            };

            var zapros = etoRedaktirovanie ?
                "UPDATE Vakansiya SET kod_dolzhnosti=@kod, nomer_otdela=@otd, status=@stat WHERE id=@id" :
                "INSERT INTO Vakansiya (kod_dolzhnosti, nomer_otdela, status) VALUES (@kod, @otd, @stat)";

            if (etoRedaktirovanie)
            {
                Array.Resize(ref parametri, parametri.Length + 1);
                parametri[parametri.Length - 1] = new SQLiteParameter("@id", redaktiruemayaStroka.Cells[0].Value);
            }

            PomoshchnikBD.VypolnitNezapros(zapros, parametri);
        }

        private void SohranitKadrovoeIzmenenie()
        {
            var idSotrudnika = PoluchitZnachenieIzSpiska("cmbSotrudnik");
            var kodDolzhnosti = PoluchitZnachenieIzSpiska("cmbDolzhnost");
            var nomerOtdela = PoluchitZnachenieIzSpiska("cmbOtdel");
            var tip = PoluchitZnachenieIzSpiska("cmbTip").ToString();

            var vakansiya = PomoshchnikBD.VypolnitZapros(
                "SELECT id, status FROM Vakansiya WHERE kod_dolzhnosti = @kod AND nomer_otdela = @otd",
                new[] {
                    new SQLiteParameter("@kod", kodDolzhnosti),
                    new SQLiteParameter("@otd", nomerOtdela)
                });

            if (vakansiya.Rows.Count == 0)
            {
                MessageBox.Show("Вакансия с выбранной должностью и отделом не существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string statusVakansii = vakansiya.Rows[0]["status"].ToString();
            if (statusVakansii != "OPEN" && tip == "Прием")
            {
                MessageBox.Show("Выбранная вакансия закрыта. Назначение невозможно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idVakansii = Convert.ToInt32(vakansiya.Rows[0]["id"]);

            if (tip == "Прием")
            {
                ObnovitStatusVakansii(idVakansii, "CLOSED");
            }
            else if (tip == "Увольнение")
            {
                ObnovitStatusVakansii(idVakansii, "OPEN");
            }
            else if (tip == "Перевод" || tip == "Повышение")
            {
                var starye = PomoshchnikBD.VypolnitZapros(
                    @"SELECT v.id FROM KadrovyeIzmeneniya k
                    JOIN Vakansiya v ON k.kod_dolzhnosti = v.kod_dolzhnosti AND k.nomer_otdela = v.nomer_otdela
                    WHERE k.id_sotrudnika = @id
                    ORDER BY k.data DESC LIMIT 1",
                    new[] { new SQLiteParameter("@id", idSotrudnika) });

                if (starye.Rows.Count > 0)
                {
                    ObnovitStatusVakansii(Convert.ToInt32(starye.Rows[0]["id"]), "OPEN");
                }
                ObnovitStatusVakansii(idVakansii, "CLOSED");
            }

            PomoshchnikBD.VypolnitNezapros(
                "INSERT INTO KadrovyeIzmeneniya (id_sotrudnika, kod_dolzhnosti, nomer_otdela, tip) VALUES (@id, @kod, @otd, @tip)",
                new[] {
                    new SQLiteParameter("@id", idSotrudnika),
                    new SQLiteParameter("@kod", kodDolzhnosti),
                    new SQLiteParameter("@otd", nomerOtdela),
                    new SQLiteParameter("@tip", tip)
                });
        }

        private void ObnovitStatusVakansii(int idVakansii, string status)
        {
            PomoshchnikBD.VypolnitNezapros(
                "UPDATE Vakansiya SET status = @stat WHERE id = @id",
                new[] {
                    new SQLiteParameter("@stat", status),
                    new SQLiteParameter("@id", idVakansii)
                });
        }

        private string PoluchitZnachenieIzPole(string name)
        {
            return Controls[name] is TextBox txt ? txt.Text : "";
        }

        private object PoluchitZnachenieIzSpiska(string name)
        {
            var cmb = Controls[name] as ComboBox;
            return cmb?.SelectedValue ?? cmb?.SelectedItem;
        }

        protected virtual void OnFormClosedEvent(EventArgs e)
        {
            FormClosedEvent?.Invoke(this, e);
        }

        private void FormaRedaktirovaniya_FormClosed(object sender, FormClosedEventArgs e)
        {
            OnFormClosedEvent(e);
        }
    }
}