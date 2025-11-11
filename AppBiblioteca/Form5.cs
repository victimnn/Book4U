using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppBiblioteca
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            if (cpbCarregando.Value < 100)
            {
                timer1.Enabled = true;
                cpbCarregando.Value = cpbCarregando.Value + 1;
            }
            else if (cpbCarregando.Value == 100)
            {
                if (GerenciadordeCarregamento.form == 1)
                {

                    timer1.Enabled = false;
                    this.Close();
                    Login f1 = new Login();
                    f1.Show();
                }
            }
        }

        
    }
}
