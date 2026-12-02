using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizMasterApp
{
    public partial class GameMenu : Form
    {
        Game game;
        public int timeLeft;
        public GameMenu()
        {
            InitializeComponent();
            game = new Game(0, "Player", 0, 10, null, null, 1, 0);
        }

        private void BTN_Answer_1_Click(object sender, EventArgs e)
        {
            game.CheckAnswer(BTN_Answer_1.Text);
            FillForm();
        }

        private void BTN_Answer_2_Click(object sender, EventArgs e)
        {
            game.CheckAnswer(BTN_Answer_2.Text);
            FillForm();
        }

        private void BTN_Answer_3_Click(object sender, EventArgs e)
        {
            game.CheckAnswer(BTN_Answer_3.Text);
            FillForm();
        }

        private void BTN_Answer_4_Click(object sender, EventArgs e)
        {
            game.CheckAnswer(BTN_Answer_4.Text);
            FillForm();
        }
        public void FillForm()
        {
            game.GetGameQuestions();
            labelQuestion.Text = Convert.ToString(game.Questions[0].QuestionString);
            BTN_Answer_1.Text = Convert.ToString(game.Questions[0].Answers[0].AnswerString);
            BTN_Answer_2.Text = Convert.ToString(game.Questions[0].Answers[1].AnswerString);
            BTN_Answer_3.Text = Convert.ToString(game.Questions[0].Answers[2].AnswerString);
            BTN_Answer_4.Text = Convert.ToString(game.Questions[0].Answers[3].AnswerString);
        }

        private void BTN_Start_Click(object sender, EventArgs e)
        {
            FillForm();
            // De resterende tijd in secondes
            timeLeft = 5;
            GameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            //Als er tijd over is dan reduceer de resterende tijd met 1 seconde.
            if (timeLeft > 0)
            {
                timeLeft = timeLeft - 1;
                var timespan = TimeSpan.FromSeconds(timeLeft);
                LBL_GameTimer.Text = timespan.ToString(@"mm\:ss");
            }
            // Als er geen tijd meer over is stop de timer.
            else
            {
                GameTimer.Stop();
                MessageBox.Show("Your score is: "+Convert.ToString(game.Score), "Time's up!", MessageBoxButtons.OK);
            }

        }
    }
}
