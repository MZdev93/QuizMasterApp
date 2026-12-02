using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace QuizMasterApp
{
    public static class DAL
    {
        private static SqlConnection connection = new SqlConnection("Data Source=DESKTOP-HE61ROS;Initial Catalog=QuizApp;Integrated Security=True");

        //Voeg een nieuwe question toe aan de database
        public static void CreateQuestion(Question question)
        {
            try
            {

                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    connection.Open();
                    command.CommandText = "INSERT INTO Question (FK_CategoryID, Difficulty, QuestionString) VALUES (@FK_CategoryID, @Difficulty, @QuestionString)";
                    command.Parameters.AddWithValue("@FK_CategoryID", question.Category.ID);
                    command.Parameters.AddWithValue("@Difficulty", question.Difficulty);
                    command.Parameters.AddWithValue("@QuestionString", question.QuestionString);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
            catch (SqlException ex) { throw ex; }
        }
        //Update een bestaande question in de database
        public static void UpdateQuestion(Question question)
        {
            try
            {

                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    connection.Open();
                    command.CommandText = "UPDATE Question SET FK_CategoryID = @FK_CategoryID, Difficulty = @Difficulty, QuestionString = @QuestionString WHERE ID = @ID";
                    command.Parameters.AddWithValue("@FK_CategoryID",0);
                    command.Parameters.AddWithValue("@Difficulty", question.Difficulty);
                    command.Parameters.AddWithValue("@QuestionString", question.QuestionString);
                    command.Parameters.AddWithValue("@ID", question.ID);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
            catch (SqlException ex) { throw ex; }
        }
        //Verwijder een question uit de database
        public static void RemoveQuestion(int questionid)
        {
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                connection.Open();
                command.CommandText = "DELETE FROM Question WHERE Id = @QuestionId";
                command.CommandType = CommandType.Text;
                command.Parameters.AddWithValue("@QuestionId", SqlDbType.Int).Value = questionid;
                command.ExecuteNonQuery();
                connection.Close();
            }
        }
        //Lees alle questions uit de database
        public static DataTable ReadQuestions(int CategoryID)
        {
            try
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    connection.Open();
                    command.CommandText = "SELECT * FROM Question WHERE FK_CategoryID = @FK_CategoryID";
                    command.Parameters.AddWithValue("@FK_CategoryID", CategoryID);
                    SqlDataAdapter sd = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    sd.Fill(dt);
                    connection.Close();
                    return dt;
                }
            }
            catch (SqlException ex) { throw ex; }
        }
        //lees een question uit de database
        public static Question ReadSingleQuestion(int questionid)
        {
            Question question = new Question();
            try
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    connection.Open();
                    command.CommandText = "SELECT * FROM Question WHERE ID = @ID";
                    command.CommandType = CommandType.Text;
                    command.Parameters.Add("@ID", SqlDbType.Int).Value = questionid;
                    SqlDataReader rdr = command.ExecuteReader();
                    while (rdr.Read())
                    {
                        question.ID = rdr.GetInt32(0);
                        //rdr.GetString(1),
                        question.Difficulty = rdr.GetInt32(2);
                        question.QuestionString = rdr.GetString(3);
                    }
                    connection.Close();
                    return question;
                }
            }
            catch (SqlException ex) { throw ex; }

        }
        public static List<Question> ReadQuestionsByCategory(int CategoryID)
        {
            try
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    connection.Open();
                    command.CommandText = "SELECT * FROM Question WHERE FK_CategoryID = @FK_CategoryID";
                    command.CommandType = CommandType.Text;
                    command.Parameters.Add("@FK_CategoryID", SqlDbType.Int).Value = CategoryID;
                    using (SqlDataReader dr = command.ExecuteReader())
                    {
                        List<Question> results = new List<Question>();

                        while (dr.Read())
                        {
                            Question newItem = new Question();

                            newItem.ID = dr.GetInt32(0);
                            newItem.Difficulty = dr.GetInt32(2);
                            newItem.QuestionString = dr.GetString(3);

                            results.Add(newItem);
                        }
                        connection.Close();
                        return results;
                    }
                }
            }
            catch (SqlException ex) { throw ex; }

        }
        //Lees alle answers uit de database
        public static DataTable ReadAnswersDT(int QuestionID)
        {
            try
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    connection.Open();
                    command.CommandText = "SELECT * FROM Answer WHERE FK_QuestionID = @FK_QuestionID";
                    command.Parameters.AddWithValue("@FK_QuestionID", QuestionID);
                    SqlDataAdapter sd = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    sd.Fill(dt);
                    connection.Close();
                    return dt;
                }
            }
            catch (SqlException ex) { throw ex; }
        }
        public static List<Answer> ReadAnswers(int QuestionID)
        {
            try
            {
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    connection.Open();
                    command.CommandText = "SELECT * FROM Answer WHERE FK_QuestionID = @FK_QuestionID";
                    command.Parameters.AddWithValue("@FK_QuestionID", QuestionID);
                    SqlDataAdapter sd = new SqlDataAdapter(command);
                    using (SqlDataReader dr = command.ExecuteReader())
                    {
                        List<Answer> results = new List<Answer>();

                        while (dr.Read())
                        {
                            Answer newItem = new Answer();

                            newItem.ID = dr.GetInt32(0);
                            newItem.AnswerString = dr.GetString(1);
                            newItem.IsAnswer = dr.GetBoolean(2);

                            results.Add(newItem);
                        }
                        connection.Close();
                        return results;
                    }
                    
                }
            }
            catch (SqlException ex) { throw ex; }
        }
        //Voeg een nieuwe answer toe aan de database
        public static void CreateAnswer(Answer answer)
        {
            List<Question> questionList = ReadQuestionsByCategory(0);
            int QuestionID;
            if (questionList.Count >= 1)
            { 
            QuestionID = questionList[questionList.Count - 1].ID;
            }
            else
            {
            QuestionID = 0;
            }
            try
            {

                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    connection.Open();
                    command.CommandText = "INSERT INTO Answer (AnswerString, IsAnswer, FK_QuestionID) VALUES (@AnswerString, @IsAnswer, @FK_QuestionID)";
                    command.Parameters.AddWithValue("@AnswerString", answer.AnswerString);
                    command.Parameters.AddWithValue("@IsAnswer", answer.IsAnswer);
                    command.Parameters.AddWithValue("@FK_QuestionID", QuestionID);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
            catch (SqlException ex) { throw ex; }
        }
        //Update een bestaande answer in de database
        public static void UpdateAnswer(Answer answer)
        {
            try
            {

                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    connection.Open();
                    command.CommandText = "UPDATE Answer SET IsAnswer = @IsAnswer, AnswerString = @AnswerString WHERE ID = @ID";
                    command.Parameters.AddWithValue("@IsAnswer", answer.IsAnswer);
                    command.Parameters.AddWithValue("@AnswerString", answer.AnswerString);
                    command.Parameters.AddWithValue("@ID", answer.ID);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
            catch (SqlException ex) { throw ex; }
        }
        //Verwijder een answer uit de database
        public static void RemoveAnswer(int answerid)
        {
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;
                connection.Open();
                command.CommandText = "DELETE FROM Answer WHERE Id = @AnswerId";
                command.CommandType = CommandType.Text;
                command.Parameters.AddWithValue("@AnswerId", SqlDbType.Int).Value = answerid;
                command.ExecuteNonQuery();
                connection.Close();
            }
        }
        //Lees alle answers uit de database
    }
}
