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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void TowardsButton_Click(object sender, EventArgs e)
        {
            outputLabel.Text = "Alive!!";

        }

        private void eastButton_Click(object sender, EventArgs e)
        {
            outputLabel.Text = "You are back to the beginning";
            this.Refresh();
            Thread.Sleep(2000);

            Form1 form1 = new Form1();
            form1.Show();
            this. Hide();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
