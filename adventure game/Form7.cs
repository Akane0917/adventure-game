using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace adventure_game
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void thxTextBox_TextChanged(object sender, EventArgs e)
        {
          

        }

        private void sayButton_Click(object sender, EventArgs e)
        {
            if (thxTextBox.Text == "Thank you")
            {
                Form8 form8 = new Form8();
                form8.Show();
                this.Hide();
            }

        }
    }
}
