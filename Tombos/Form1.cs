namespace Tombos
{
    public partial class Form1 : Form
    {
        private readonly List<int> _szamok = new List<int>();

        public Form1()
        {
            InitializeComponent();

            lblOsszeg.Text = "Összeg: 0";
        }

        private void btnHozzaad_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSzam.Text.Trim(), out int n))
            {
                MessageBox.Show("Kérlek, adj meg egy egész számot!", "Hiba",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSzam.SelectAll();
                txtSzam.Focus();
                return;
            }

            _szamok.Add(n);

            // Opcionális: listázás
            if (lstSzamok != null)
                lstSzamok.Items.Add(n);

            // Összeg frissítése
            int osszeg = _szamok.Sum();
            lblOsszeg.Text = $"Összeg: {osszeg}";

            txtSzam.Clear();
            txtSzam.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private int _futoOsszeg = 0;

        public ListBox lstSzamok { get; private set; }

        private void btnHozzaad_Click_1(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSzam.Text.Trim(), out int n)) return;

            _szamok.Add(n);
            _futoOsszeg += n;
            lblOsszeg.Text = $"Összeg: {_futoOsszeg}";
        }
    }
}
