namespace KimMilyonerOlmakİster
{
    public partial class GirisEkrani : Form
    {



        public GirisEkrani()
        {
            InitializeComponent();
        }

        private void basla_Click(object sender, EventArgs e)
        {
            Form2 mainForm = new Form2();
            mainForm.Show();
            this.Hide();
        }

        private void klavuz_Click(object sender, EventArgs e)
        {
            Form3 mainForm = new Form3();
            mainForm.Show();
            this.Hide();
        }

        private void GirisEkrani_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
