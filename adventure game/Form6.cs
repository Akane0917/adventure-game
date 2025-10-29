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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void hideButton_Click(object sender, EventArgs e)
        {
            outputLabel.Text = "You can't get out of the forest GAME OVER";
            this.Refresh();
            Thread.Sleep(2000);
            
            this.Close();
        }

        private void waveButton_Click(object sender, EventArgs e)
        {
            outputLabel.Text = "They will rescue you";
        }

        private void continueButton_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
            this.Hide();
        }
    }
}
