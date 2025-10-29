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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void climbButton_Click(object sender, EventArgs e)
        {
            outputLabel.Text = "Nice dicision";
        }

        private void walkButton_Click(object sender, EventArgs e)
        {
            outputLabel.Text = "You are lost in the woods all your life,,, GAME OVER";
            this.Refresh();
            Thread.Sleep(2000);
            this.Close();

                
        }

        private void continueButton_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }
    }
}
