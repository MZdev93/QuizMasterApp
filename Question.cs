using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizMasterApp
{
    public class Question
    {
        public int ID { get; set; }
        public string QuestionString { get; set; }
        public Category Category { get; set; }
        public List<Answer> Answers { get; set; }
        public int Difficulty { get; set; }

        public Question(int ID, int Difficulty, string QuestionString, Category category) 
        {
            this.ID = ID;
            this.Difficulty = Difficulty;
            this.QuestionString = QuestionString;
        }

        public Question(int Difficulty, string QuestionString, Category category)
        {
            this.Difficulty = Difficulty;
            this.QuestionString = QuestionString;
            this.Category = category;
        }

        public Question()
        {

        }

        //Lees een vraag uit de database
        public void ReadSingleQuestion(int QuestionID)
        {
            Question question = DAL.ReadSingleQuestion(QuestionID);
            this.ID = question.ID;
            this.QuestionString = question.QuestionString;  
            this.Difficulty= question.Difficulty;            
        }

        public DataTable ReadQuestions(int CategoryID)
        {
            return DAL.ReadQuestions(CategoryID);            
        }
        //Maak een nieuwe vraag aan in de database
        public void CreateQuestion()
        {
            Question question = new Question(this.Difficulty, this.QuestionString, this.Category);
            DAL.CreateQuestion(question);
        }
        //Update een vraag uit de database
        public void UpdateQuestion(Question question)
        {
            DAL.UpdateQuestion(question);
        }
        //Verwijder een vraag uit de database
        public void DeleteQuestion(int QuestionID)
        {
           DAL.RemoveQuestion(QuestionID);
        }
    }
}
