using static WinFormsApp1.PomoshchnikBD;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            PomoshchnikBD.SozdatBazu();
        }
        private void KnopkaUpravlenie_Click(object sender, EventArgs e)
        {
            var formaUpravleniya = new ManagementForm();
            formaUpravleniya.ShowDialog();
        }

        private void KnopkaOtchety_Click(object sender, EventArgs e)
        {
            var formaOtchetov = new ReportsForm();
            formaOtchetov.ShowDialog();
        }

        private void KnopkaVihod_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Давыдова Анна ИС-36 \n" +
                "Курсовая работа");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
