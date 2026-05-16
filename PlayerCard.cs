using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartFootballCard
{
    public partial class PlayerCard : Form
    {
        public PlayerCard()
        {
            InitializeComponent();
        }

        public void SetPlayerData(
            string name,
            string team,
            string position,
            string country,
            string matches,
            string speed,
            string age,
            Image img)

        {
            lblCardName.Text = $"Name: {name}";
            lblCardAge.Text = $"Age: {age}";
            lblCardCountry.Text = $"Country: {country}";
            lblCardTeam.Text = $"Team: {team}";
            lblCardPosition.Text = $"Position: {position}";
            lblCardSpeed.Text = $"Speed: {speed}";
            lblCardMatches.Text = $"Matches: {matches}";

            picCardPlayer.Image = img;
        }



        private void lblCardName_Click(object sender, EventArgs e)
        {

        }

        private void lblCardTeam_Click(object sender, EventArgs e)
        {

        }
    }
}
