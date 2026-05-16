
namespace SmartFootballCard
{
    partial class PlayerCard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCardName = new Label();
            lblCardPosition = new Label();
            lblCardTeam = new Label();
            button1 = new Button();
            picCardPlayer = new PictureBox();
            lblCardAge = new Label();
            lblCardSpeed = new Label();
            lblCardMatches = new Label();
            lblCardCountry = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)picCardPlayer).BeginInit();
            SuspendLayout();
            // 
            // lblCardName
            // 
            lblCardName.AutoSize = true;
            lblCardName.FlatStyle = FlatStyle.Popup;
            lblCardName.Font = new Font("Goudy Old Style", 12F, FontStyle.Bold);
            lblCardName.ForeColor = Color.GreenYellow;
            lblCardName.Location = new Point(201, 340);
            lblCardName.Name = "lblCardName";
            lblCardName.Size = new Size(76, 28);
            lblCardName.TabIndex = 0;
            lblCardName.Text = "Name:";
            lblCardName.Click += lblCardName_Click;
            // 
            // lblCardPosition
            // 
            lblCardPosition.AutoSize = true;
            lblCardPosition.FlatStyle = FlatStyle.Popup;
            lblCardPosition.Font = new Font("Goudy Old Style", 12F, FontStyle.Bold);
            lblCardPosition.ForeColor = Color.GreenYellow;
            lblCardPosition.Location = new Point(114, 464);
            lblCardPosition.Name = "lblCardPosition";
            lblCardPosition.Size = new Size(101, 28);
            lblCardPosition.TabIndex = 1;
            lblCardPosition.Text = "Position:";
            // 
            // lblCardTeam
            // 
            lblCardTeam.AutoSize = true;
            lblCardTeam.FlatStyle = FlatStyle.Popup;
            lblCardTeam.Font = new Font("Goudy Old Style", 12F, FontStyle.Bold);
            lblCardTeam.ForeColor = Color.GreenYellow;
            lblCardTeam.Location = new Point(378, 465);
            lblCardTeam.Name = "lblCardTeam";
            lblCardTeam.Size = new Size(73, 28);
            lblCardTeam.TabIndex = 2;
            lblCardTeam.Text = "Team:";
            lblCardTeam.Click += lblCardTeam_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Silver;
            button1.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(466, 633);
            button1.Name = "button1";
            button1.Size = new Size(125, 32);
            button1.TabIndex = 3;
            button1.Text = "Export PDF";
            button1.UseVisualStyleBackColor = false;
            // 
            // picCardPlayer
            // 
            picCardPlayer.BackColor = Color.Gainsboro;
            picCardPlayer.BackgroundImageLayout = ImageLayout.Zoom;
            picCardPlayer.Location = new Point(197, 105);
            picCardPlayer.Name = "picCardPlayer";
            picCardPlayer.Size = new Size(223, 211);
            picCardPlayer.TabIndex = 4;
            picCardPlayer.TabStop = false;
            // 
            // lblCardAge
            // 
            lblCardAge.AutoSize = true;
            lblCardAge.FlatStyle = FlatStyle.Popup;
            lblCardAge.Font = new Font("Goudy Old Style", 12F, FontStyle.Bold);
            lblCardAge.ForeColor = Color.GreenYellow;
            lblCardAge.Location = new Point(378, 419);
            lblCardAge.Name = "lblCardAge";
            lblCardAge.Size = new Size(55, 28);
            lblCardAge.TabIndex = 8;
            lblCardAge.Text = "Age:";
            // 
            // lblCardSpeed
            // 
            lblCardSpeed.AutoSize = true;
            lblCardSpeed.FlatStyle = FlatStyle.Popup;
            lblCardSpeed.Font = new Font("Goudy Old Style", 12F, FontStyle.Bold);
            lblCardSpeed.ForeColor = Color.GreenYellow;
            lblCardSpeed.Location = new Point(379, 511);
            lblCardSpeed.Name = "lblCardSpeed";
            lblCardSpeed.Size = new Size(76, 28);
            lblCardSpeed.TabIndex = 7;
            lblCardSpeed.Text = "Speed:";
            // 
            // lblCardMatches
            // 
            lblCardMatches.AutoSize = true;
            lblCardMatches.FlatStyle = FlatStyle.Popup;
            lblCardMatches.Font = new Font("Goudy Old Style", 12F, FontStyle.Bold);
            lblCardMatches.ForeColor = Color.GreenYellow;
            lblCardMatches.Location = new Point(114, 512);
            lblCardMatches.Name = "lblCardMatches";
            lblCardMatches.Size = new Size(98, 28);
            lblCardMatches.TabIndex = 6;
            lblCardMatches.Text = "Matches:";
            // 
            // lblCardCountry
            // 
            lblCardCountry.AutoSize = true;
            lblCardCountry.FlatStyle = FlatStyle.Popup;
            lblCardCountry.Font = new Font("Goudy Old Style", 12F, FontStyle.Bold);
            lblCardCountry.ForeColor = Color.GreenYellow;
            lblCardCountry.Location = new Point(112, 417);
            lblCardCountry.Name = "lblCardCountry";
            lblCardCountry.Size = new Size(100, 28);
            lblCardCountry.TabIndex = 5;
            lblCardCountry.Text = "Country:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.LightSeaGreen;
            label4.Font = new Font("Goudy Old Style", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(148, 36);
            label4.Name = "label4";
            label4.Size = new Size(315, 51);
            label4.TabIndex = 6;
            label4.Text = "Player Stat Card";
            // 
            // PlayerCard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateBlue;
            ClientSize = new Size(603, 677);
            Controls.Add(picCardPlayer);
            Controls.Add(lblCardSpeed);
            Controls.Add(lblCardAge);
            Controls.Add(lblCardMatches);
            Controls.Add(label4);
            Controls.Add(lblCardCountry);
            Controls.Add(lblCardPosition);
            Controls.Add(button1);
            Controls.Add(lblCardTeam);
            Controls.Add(lblCardName);
            Name = "PlayerCard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PlayerCard";
            ((System.ComponentModel.ISupportInitialize)picCardPlayer).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private Label lblCardName;
        private Label lblCardPosition;
        private Label lblCardTeam;
        private PictureBox picCardPlayer;
        private Label label4;
        private Label lblCardSpeed;
        private Label lblCardMatches;
        private Label lblCardCountry;
        private Label lblCardAge;
    }
}