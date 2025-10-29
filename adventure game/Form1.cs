using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace adventure_game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            outputLabel.Text = "Alive!!";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void northButton_Click(object sender, EventArgs e)
        {
            outputLabel.Text = "Nice!!";
            this.Refresh();
            Thread.Sleep(2000);

            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
          
            

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void continueButton_Click(object sender, EventArgs e)
        {   this.Hide();
                Form2 form2 = new Form2();
                form2.Show();
            
            
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
