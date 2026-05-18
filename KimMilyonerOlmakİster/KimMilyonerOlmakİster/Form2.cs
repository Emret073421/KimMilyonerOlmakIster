using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Windows.Forms.DataFormats;


namespace KimMilyonerOlmakİster
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        int sayac;
        string cevap;
        int i = 0;
        int ödülseviyesi = 0;
        int u;
        private void Form2_Load(object sender, EventArgs e)
        {
            KMOİ();
        }
        string dosyaYolu;
        string[] satirlar;
        string[] parcalar;
        List<int> kullanilanSorularkolay = new List<int>();
        List<int> kullanilanSorularorta = new List<int>();
        List<int> kullanilanSorularzor = new List<int>();
        Random random = new Random();
        private void KMOİ()
        {
            Button[] k = { btn500, btn1000, btn2000, btn4000, btn8000, btn16000, btn32000, btn64000, btn125000, btn250000, btn500000, btn1000000 };

            if (ödülseviyesi < 2)
            {
                Sayac.Interval = 1000;
                Sayac.Tick -= timer1_Tick;
                Sayac.Tick += timer1_Tick;
                Sayac.Start();

                sayac = 20;
                dosyaYolu = @"C:\Users\emret\OneDrive\Masaüstü\Üniversite\KimMilyonerOlmakİster\Kim Milyoner Olmak İster\KolaySorular.txt";
                satirlar = File.ReadAllLines(dosyaYolu);
                int x;

                do
                {
                    x = random.Next(0, 6);
                } while (kullanilanSorularkolay.Contains(x));

                kullanilanSorularkolay.Add(x);

                u = x;
                parcalar = satirlar[x].Split(':');
                sorukutusu.Text = parcalar[0].Trim();
                A.Text = parcalar[1].Trim();
                B.Text = parcalar[2].Trim();
                C.Text = parcalar[3].Trim();
                D.Text = parcalar[4].Trim();
                cevap = parcalar[5].Trim();

                k[i].BackColor = Color.Green;
                i++;

            }

            if (1 < ödülseviyesi && ödülseviyesi < 8)
            {
                Sayac.Interval = 1000;
                Sayac.Tick -= timer1_Tick;
                Sayac.Tick += timer1_Tick;
                Sayac.Start();
                sayac = 40;

                dosyaYolu = @"C:\Users\emret\OneDrive\Masaüstü\Üniversite\KimMilyonerOlmakİster\Kim Milyoner Olmak İster\OrtaSorular.txt";
                satirlar = File.ReadAllLines(dosyaYolu);
                int x;

                do
                {
                    x = random.Next(0, 12);
                } while (kullanilanSorularorta.Contains(x));

                kullanilanSorularorta.Add(x);

                u = x;
                parcalar = satirlar[x].Split(':');
                sorukutusu.Text = parcalar[0].Trim();
                A.Text = parcalar[1].Trim();
                B.Text = parcalar[2].Trim();
                C.Text = parcalar[3].Trim();
                D.Text = parcalar[4].Trim();
                cevap = parcalar[5].Trim();
                k[i].BackColor = Color.Green;
                i++;
            }

            if (7 < ödülseviyesi && ödülseviyesi < 12)
            {
                dosyaYolu = @"C:\Users\emret\OneDrive\Masaüstü\Üniversite\KimMilyonerOlmakİster\Kim Milyoner Olmak İster\ZorSorular.txt";

                satirlar = File.ReadAllLines(dosyaYolu);
                int x;

                do
                {
                    x = random.Next(0, 12);
                } while (kullanilanSorularzor.Contains(x));

                kullanilanSorularzor.Add(x);

                sayackutusu.Text = "Z";

                u= x;
                parcalar = satirlar[x].Split(':');
                sorukutusu.Text = parcalar[0].Trim();
                A.Text = parcalar[1].Trim();
                B.Text = parcalar[2].Trim();
                C.Text = parcalar[3].Trim();
                D.Text = parcalar[4].Trim();
                cevap = parcalar[5].Trim();
                k[i].BackColor = Color.Green;
                i++;
            }
            if (ödülseviyesi == 2)
            {
                Sayac.Stop();
                var result = MessageBox.Show("Baraj soruyu çözdüğünüz için 1.000 TL kazandınız.Devam etmek istermisiniz?", "", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    this.Close();
                    GirisEkrani yeniForm = new GirisEkrani();
                    yeniForm.Show();
                }

            }

            if (ödülseviyesi == 9)
            {
                Sayac.Stop();
                var result = MessageBox.Show("Baraj soruyu çözdüğünüz için 125.000 TL kazandınız.Devam etmek istermisiniz?", "", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    this.Close();
                    GirisEkrani yeniForm = new GirisEkrani();
                    yeniForm.Show();
                }
            }

            ödülseviyesi++;

            if (ödülseviyesi == 12)
            {
                Sayac.Stop();
                var result = MessageBox.Show("1.000.000 TL kazandınız.Yeniden oynamak istermisiniz?", "", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    this.Close();
                    Form2 yeniForm = new Form2();
                    yeniForm.Show();
                }
                else
                {
                    this.Close();
                    GirisEkrani yeniForm = new GirisEkrani();
                    yeniForm.Show();
                }
            }
            A.Enabled = true; A.BackColor = Color.Black;
            B.Enabled = true; B.BackColor = Color.Black;
            C.Enabled = true; C.BackColor = Color.Black;
            D.Enabled = true; D.BackColor = Color.Black;
        }

        private void telefon_Click(object sender, EventArgs e)
        {
            Form4 mainForm = new Form4(parcalar = satirlar[u].Split(':'));
            mainForm.Show();
            telefon.Enabled = false;
        }
        
        private void Yarı_Click(object sender, EventArgs e)
        {
            List<int> silinencevaplar = new List<int>();
            for (int i = 0; i < 2; i++)
            {
                Random random = new Random();
                int x;
                do{
                    do{
                        x = random.Next(1, 5);
                    }while (silinencevaplar.Contains(x));
                } while (parcalar[x].ToString() == parcalar[5].ToString());
                silinencevaplar.Add(x);
                if (x == 1) { A.Enabled = false; }
                if (x == 2) { B.Enabled = false; }
                if (x == 3) { C.Enabled = false; }
                if (x == 4) { D.Enabled = false; }
            }
            Yarı.Enabled = false;
        }
        private void Seyirci_Click(object sender, EventArgs e)
        {
            if (parcalar[5] == parcalar[1]) { MessageBox.Show("Seyirci tarafından en çok oy alan şık:A"); }
            if (parcalar[5] == parcalar[2]) { MessageBox.Show("Seyirci tarafından en çok oy alan şık:B"); }
            if (parcalar[5] == parcalar[3]) { MessageBox.Show("Seyirci tarafından en çok oy alan şık:C"); }
            if (parcalar[5] == parcalar[4]) { MessageBox.Show("Seyirci tarafından en çok oy alan şık:D"); }
            Seyirci.Enabled = false;
        }

        int sorusayac = 3;
        private void Toplu_Click(object sender, EventArgs e)
        {
            Sayac.Stop();
            soru.Interval = 1000;
            soru.Tick -= soru_Tick;
            soru.Tick += soru_Tick;
            soru.Start();
            Button basılan = (Button)sender;
            A.Enabled = false;
            B.Enabled = false;
            C.Enabled = false;
            D.Enabled = false;
            konrol(basılan);
        }

        private void konrol(Button basılan)
        {
            if (basılan.Text == cevap.ToString())
            {
                basılan.BackColor = Color.Green;
            }
            else
            {
                basılan.BackColor = Color.Red;
                var result = MessageBox.Show("Kaybettiniz. Yeniden başlamak istermisiniz?", "", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    this.Close();
                    Form2 yeniForm = new Form2();
                    yeniForm.Show();
                }
                else
                {
                    GirisEkrani mainForm = new GirisEkrani();
                    mainForm.Show();
                    this.Hide();
                }
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (sayac > 0)
            {
                sayac--;
                sayackutusu.Text = sayac.ToString();
            }
            else
            {
                Sayac.Stop();
                var result = MessageBox.Show("Süre doldu kaybettiniz. Yeniden başlamak istermisiniz?", "", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    this.Close();
                    Form2 yeniForm = new Form2();
                    yeniForm.Show();
                }
                else
                {
                    GirisEkrani mainForm = new GirisEkrani();
                    mainForm.Show();
                    this.Hide();
                }
            }
        }

        private void soru_Tick(object sender, EventArgs e)
        {
            if (sorusayac > 0)sorusayac--;
            else{soru.Stop();sorusayac = 3;
            KMOİ();}
        }
    }
}