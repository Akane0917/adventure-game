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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            outputLabel.Text = "You fell off the cliff   GAME OVER";
            this.Refresh();
            Thread.Sleep(2000);
            this.Close();

            
        }

        private void investigateButton_Click(object sender, EventArgs e)
        {
            outputLabel.Text = "There was a dog!";
        }

        private void continueButton_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();

        }

        private void outputLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
