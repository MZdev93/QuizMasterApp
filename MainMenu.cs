namespace QuizMasterApp
{
    public partial class Form1 : Form
    {
        ManageQuestions manageQuestions;
        GameMenu gameMenu;
        public Form1()
        {
            InitializeComponent();
        }

        private void BTN_ManageQuestions_Click(object sender, EventArgs e)
        {
            if (manageQuestions == null)
            {
                manageQuestions = new ManageQuestions();
            }
            manageQuestions.Tag = this;
            manageQuestions.StartPosition = FormStartPosition.Manual;
            manageQuestions.Location = this.Location;
            manageQuestions.Show(this);
            Hide();
        }

        private void BTN_Play_Click(object sender, EventArgs e)
        {
            if (gameMenu == null)
            {
                gameMenu = new GameMenu();
            }
            gameMenu.Tag = this;
            gameMenu.StartPosition = FormStartPosition.Manual;
            gameMenu.Location = this.Location;
            gameMenu.Show(this);
            Hide();
        }

        private void BTN_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BTN_Settings_Click(object sender, EventArgs e)
        {

        }
    }
}