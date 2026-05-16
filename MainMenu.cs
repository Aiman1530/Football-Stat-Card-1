namespace SmartFootballCard
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();

            button1.MouseEnter += button1_MouseEnter;
            button1.MouseLeave += button1_MouseLeave;

            button1.FlatStyle = FlatStyle.Flat;
            button1.BackColor = Color.DarkBlue;
            button1.ForeColor = Color.White;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            PlayerEntryForm entry = new PlayerEntryForm();
            entry.Show();
            this.Hide();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.LightBlue;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = Color.DarkBlue;
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
    

