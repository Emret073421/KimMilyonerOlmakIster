using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KimMilyonerOlmakİster
{
    public partial class Form4 : Form
    {
        string mehmet;
        string aslı;
        string ilker;
        string ayse;
        public Form4(string[] parcalar)
        {
            InitializeComponent();
            mehmet = parcalar[6];
            aslı  = parcalar[7];
            ilker = parcalar[8];
            ayse = parcalar[9];
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void aramatoplu_Clik(object sender, EventArgs e)
        {
            Button k = (Button)sender;
            if (k.Text == "Mehmet") {MessageBox.Show(mehmet);}
            if (k.Text == "Aslı"  ) {MessageBox.Show(aslı);  }
            if (k.Text == "İlker" ) {MessageBox.Show(ilker); }
            if (k.Text == "Ayşe"  ) {MessageBox.Show(ayse);  }
            this.Close();
        }
    }
}
