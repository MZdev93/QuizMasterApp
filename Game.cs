using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizMasterApp
{
    public class Game
    {
        public int CategoryID { get; set; }
        public string PlayerName { get; set; }
        public int CurrentQuestion { get; set; }
        public int GameTime { get; set; }
        public List<Question> Questions { get; set; }
        public List<Question> QuestionsAnswered { get; set; }
        public int Difficulty { get; set; }
        public int Score { get; set; }

        public Game(int CategoryID, string PlayerName, int CurrentQuestion, int GameTime, List<Question> Questions, List<Question> QuestionsAnswered, int Difficulty, int Score)
        {
            this.CategoryID = CategoryID;
            this.PlayerName = PlayerName;
            this.CurrentQuestion = CurrentQuestion;
            this.GameTime = GameTime;
            this.Questions = Questions;
            this.QuestionsAnswered = QuestionsAnswered;
            this.Difficulty = Difficulty;
            this.Score = Score;
        }

        public void GetGameQuestions()
        {
            if (Questions == null)
            {
                List<Question> questionList = new List<Question>();
                List<Question> questionAnswerList = new List<Question>();
                questionList = DAL.ReadQuestionsByCategory(CategoryID);
                foreach (Question question in questionList)
                {
                    question.Answers = DAL.ReadAnswers(question.ID);
                    questionAnswerList.Add(question);
                }
                this.Questions = questionAnswerList;
            }
        }

        public void CheckAnswer(string GivenAnswer)
        {
            foreach (Answer answer in Questions[0].Answers)
            {
                if (answer.AnswerString == GivenAnswer)
                {
                    if(answer.IsAnswer == true)
                    {
                        Score++;
                        System.Windows.Forms.MessageBox.Show("Correct!");
                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Sorry that's not right");
                    }
                }
            }
            Questions.RemoveAt(0);
            CurrentQuestion++;
        }
    }
}
