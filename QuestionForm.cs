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
    public partial class QuestionForm : Form
    {
        int answerID1;
        int answerID2;
        int answerID3;
        int answerID4;
        public QuestionForm(int QuestionID, bool Update)
        {
            InitializeComponent();
            //Sla QuestionID op in een label, dit is later voor de update van de entiteit nodig
            LBL_QuestionID.Text = QuestionID.ToString();
            //Controleer of dit formulier gebruikt wordt voor een nieuwe entiteit of voor een update
            if (Update)
            {
                //Vul het formulier met de huidige gegevens uit de database
                QuestionForm_Load();
                //Enable alleen de update knop
                BTN_QuestionFormCreate.Enabled = false;
                BTN_QuestionFormUpdate.Enabled = true;
            }
            else
            {
                //Enable alleen de aanmaak knop
                BTN_QuestionFormCreate.Enabled = true;
                BTN_QuestionFormUpdate.Enabled = false;

                // Selecteer een standaardwaarde voor zowel category als de difficulty 
                CB_QuestionFormCategory.SelectedIndex = 0;
                CB_QuestionFormDifficulty.SelectedIndex = 0;
            }
        }

        //Maak een nieuwe vraag aan op basis van de gegevens in de form
        private void BTN_QuestionFormCreate_Click(object sender, EventArgs e)
        {
            Category category = new Category(CB_QuestionFormCategory.SelectedIndex);
            Question question = new Question(CB_QuestionFormDifficulty.SelectedIndex, TB_QuestionString.Text, category);
            question.CreateQuestion();

            Answer answer1 = new Answer(0, TB_Answer1.Text, CB_Answer1.Checked);
            Answer answer2 = new Answer(0, TB_Answer2.Text, CB_Answer2.Checked);
            Answer answer3 = new Answer(0, TB_Answer3.Text, CB_Answer3.Checked);
            Answer answer4 = new Answer(0, TB_Answer4.Text, CB_Answer4.Checked);
            answer1.CreateAnswer();
            answer2.CreateAnswer();
            answer3.CreateAnswer();
            answer4.CreateAnswer();

            MessageBox.Show("Question created");
        }
        //Update een vraag aan op basis van de gegevens in de form
        private void BTN_QuestionFormUpdate_Click(object sender, EventArgs e)
        {
            int QuestionID = Convert.ToInt32(LBL_QuestionID.Text);
            Category category = new Category(CB_QuestionFormCategory.SelectedIndex);
            Question question = new Question(QuestionID, CB_QuestionFormDifficulty.SelectedIndex, TB_QuestionString.Text, category);
            question.UpdateQuestion(question);

            Answer answer1 = new Answer(answerID1, TB_Answer1.Text, CB_Answer1.Checked);
            answer1.UpdateAnswer(answer1);
            Answer answer2 = new Answer(answerID2, TB_Answer2.Text, CB_Answer2.Checked);
            answer1.UpdateAnswer(answer2);
            Answer answer3 = new Answer(answerID3, TB_Answer3.Text, CB_Answer3.Checked);
            answer1.UpdateAnswer(answer3);
            Answer answer4 = new Answer(answerID4, TB_Answer4.Text, CB_Answer4.Checked);
            answer1.UpdateAnswer(answer4);

            MessageBox.Show("Question updated");
        }

        //Vul het formulier met gegevens uit de database
        private void QuestionForm_Load()
        {
            int QuestionID = Convert.ToInt32(LBL_QuestionID.Text);
            Question question = new Question();
            question.ReadSingleQuestion(QuestionID);
            TB_QuestionString.Text = question.QuestionString;
            CB_QuestionFormCategory.SelectedIndex = 0;
            CB_QuestionFormDifficulty.SelectedIndex = question.Difficulty;

            Answer answer = new Answer();
            List<Answer> answerList = new List<Answer>();
            answerList = answer.ReadAnswers(QuestionID);
            TB_Answer1.Text = answerList[0].AnswerString;
            TB_Answer2.Text = answerList[1].AnswerString;
            TB_Answer3.Text = answerList[2].AnswerString;
            TB_Answer4.Text = answerList[3].AnswerString;
            CB_Answer1.Checked = answerList[0].IsAnswer;
            CB_Answer2.Checked = answerList[1].IsAnswer;
            CB_Answer3.Checked = answerList[2].IsAnswer;
            CB_Answer4.Checked = answerList[3].IsAnswer;
            answerID1 = answerList[0].ID;
            answerID2 = answerList[1].ID;
            answerID3 = answerList[2].ID;
            answerID4 = answerList[3].ID;
        }

    }
}
