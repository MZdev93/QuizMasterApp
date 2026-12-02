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
    public partial class ManageQuestions : Form
    {
        public ManageQuestions()
        {
            InitializeComponent();
            Question question = new Question();
            DGV_ManageQuestions.DataSource = question.ReadQuestions(0);
        }

        private void BTN_ManageQuestionsCreate_Click(object sender, EventArgs e)
        {
            QuestionForm questionForm = new QuestionForm(0, false);
            questionForm.ShowDialog();
        }

        private void BTN_ManageQuestionsUpdate_Click(object sender, EventArgs e)
        {
            int QuestionID = (int)DGV_ManageQuestions.SelectedRows[0].Cells[0].Value;
            QuestionForm questionForm = new QuestionForm(QuestionID, true);
            questionForm.ShowDialog();

        }

        private void BTN_ManageQuestionsDelete_Click(object sender, EventArgs e)
        {
            int QuestionID = (int)DGV_ManageQuestions.SelectedRows[0].Cells[0].Value;
            Question question = new Question();
            question.DeleteQuestion(QuestionID);
            DGV_ManageQuestions.DataSource = question.ReadQuestions(0);

        }

        private void BTN_ManageQuestionsBack_Click(object sender, EventArgs e)
        {
            Owner.Show();
            Hide();
        }

        private void ManageQuestions_Load(object sender, EventArgs e)
        {
            Question question = new Question();
            DGV_ManageQuestions.DataSource = question.ReadQuestions(0);
        }
    }
}
