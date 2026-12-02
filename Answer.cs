using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizMasterApp
{
    public class Answer
    {
        public int ID { get; set; }
        public string AnswerString { get; set; }
        public bool IsAnswer { get; set; }
        public Answer(int ID, string AnswerString, bool IsAnswer)
        {
            this.ID = ID;
            this.AnswerString = AnswerString;
            this.IsAnswer = IsAnswer;
        }
        public Answer(string AnswerString, bool IsAnswer)
        {
            this.AnswerString = AnswerString;
            this.IsAnswer = IsAnswer;
        }
        public Answer()
        {

        }

        public void CreateAnswer()
        {
            Answer answer = new Answer(this.AnswerString, this.IsAnswer);
            DAL.CreateAnswer(answer);

        }
        public void UpdateAnswer(Answer answer)
        {
            DAL.UpdateAnswer(answer);
        }
        public List<Answer> ReadAnswers(int QuestionID)
        {
            return DAL.ReadAnswers(QuestionID);
        }
    }
    
}
