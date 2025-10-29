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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void goButton_Click(object sender, EventArgs e)
        {
            outputLabel.Text = "Recovers stamina";
        }

        private void stayButton_Click(object sender, EventArgs e)
        {
            outputLabel.Text = "You froze to death GAME OVER";
            this.Refresh();
            Thread .Sleep(2000);
            this.Close();

        }

        private void continueButton_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this .Hide();
        }
    }
}
