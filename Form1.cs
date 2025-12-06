namespace GymMembershipSystem
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MembersForm m = new MembersForm();
            m.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PaymentsForm p = new PaymentsForm();
            p.ShowDialog();
        }
    }
}
