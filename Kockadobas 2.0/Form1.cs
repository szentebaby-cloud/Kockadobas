namespace Kockadobas_2._0
{
    public partial class Form1 : Form
    {
        private readonly Random _rng = new Random();

        private int _sumJ1 = 0;
        private int _sumJ2 = 0;

        public Form1()
        {
            InitializeComponent();

            pbJ1.Minimum = 0; pbJ1.Maximum = 21; pbJ1.Value = 0;
            pbJ2.Minimum = 0; pbJ2.Maximum = 21; pbJ2.Value = 0;

            btnJ1.Click += btnJ1_Click;
            btnJ2.Click += btnJ2_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnJ1_Click(object sender, EventArgs e)
        {
            Dobas(jatekos: 1);
        }

        private void btnJ2_Click(object sender, EventArgs e)
        {
            Dobas(jatekos: 2);
        }
        private void Dobas(int jatekos)
        {
            int dobott = _rng.Next(1, 7);
            MessageBox.Show($"Dobás: {dobott}", $"{jatekos}. játékos");

            if (jatekos == 1)
            {
                _sumJ1 += dobott;
                pbJ1.Value = Clamp(_sumJ1, 0, 21);

                if (_sumJ1 >= 21)
                    Gyoztes(1);
            }
            else
            {
                _sumJ2 += dobott;
                pbJ2.Value = Clamp(_sumJ2, 0, 21);

                if (_sumJ2 >= 21)
                    Gyoztes(2);
            }
        }

        private void Gyoztes(int jatekos)
        {
            btnJ1.Enabled = false;
            btnJ2.Enabled = false;

            MessageBox.Show($"{jatekos}. játékos nyert!", "Vége",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
