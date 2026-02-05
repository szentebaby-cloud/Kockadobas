namespace Kockadobas
{
    public partial class Form1 : Form
    {

        private readonly Random _rng = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnDob_Click(object sender, EventArgs e)
        {
            int dobott = _rng.Next(1, 7); // 1..6 (felsõ határ kizárt)
            MessageBox.Show($"A dobás eredménye: {dobott}", "Kockadobás");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
