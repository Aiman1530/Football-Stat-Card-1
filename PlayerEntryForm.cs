using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SmartFootballCard
{
    public partial class PlayerEntryForm : Form
    {
        public PlayerEntryForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {


            OpenFileDialog op = new OpenFileDialog();

            op.Filter = "Image Files|*.jpg;*.png;*.jpeg";

            if (op.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(op.FileName);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Data Added Successfully!", "Success", MessageBoxButtons.OK,
                MessageBoxIcon.Information);


        }

        private void button3_Click(object sender, EventArgs e)
        {
            PlayerCard card = new PlayerCard();
           


            card.Show();

            card.SetPlayerData(
                textBox1.Text,
                comboBox1.Text,
                comboBox2.Text,
                textBox5.Text,
                textBox3.Text,
                textBox2.Text,
                textBox4.Text,
                pictureBox1.Image
            );

            card.Refresh();
            card.Update();
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
