using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace WindowsFormsApplication1
{
    public partial class frmTest : Form
    {
        OleDbConnection cn = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\quiz app\QuizDB.mdb");

        int currentQuestionIndex = 0;
        DataTable questionsTable;
        int score = 0;
        int totalQuestions = 0;
        private int timeLeft = 600; // 10 minutes in seconds
        string strStudentName = "";

        public frmTest()
        {
            InitializeComponent();
        }
        public frmTest(string message)
        {
            InitializeComponent();
            lblTopicName.Text = message;
        }

        private void LoadQuestions()
        {
            string query = "SELECT * FROM Questions_Answers WHERE Topic='" + lblTopicName.Text + "'";
            //using (OleDbConnection conn = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\quiz app\QuizDB.mdb"))
            //{
            //conn.Open();
            OleDbDataAdapter adapter = new OleDbDataAdapter(query, cn);
            questionsTable = new DataTable();
            adapter.Fill(questionsTable);
            totalQuestions = questionsTable.Rows.Count;
            //}

            if (totalQuestions > 0)
            {
                DisplayQuestion(currentQuestionIndex);
            }
        }

        private void DisplayQuestion(int index)
        {
            if (index >= 0 && index < totalQuestions)
            {
                lblQno.Text = Convert.ToString(Convert.ToInt32(index) + 1);
                lblQuestion.Text = questionsTable.Rows[index]["Q_name"].ToString();
                optQ1.Text = questionsTable.Rows[index]["OptionA"].ToString();
                optQ2.Text = questionsTable.Rows[index]["OptionB"].ToString();
                optQ3.Text = questionsTable.Rows[index]["OptionC"].ToString();
                optQ4.Text = questionsTable.Rows[index]["OptionD"].ToString();

                optQ1.Checked = false;
                optQ2.Checked = false;
                optQ3.Checked = false;
                optQ4.Checked = false;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void frmTest_Load(object sender, EventArgs e)
        {
            strStudentName = frmStudentLogin.StdName.ToString();
            //MessageBox.Show(strStudentName.ToString());

            lblSubjectName.Text = frmChoosingTopic.strSubject.ToString();

            optQ1.Checked = false;
            optQ2.Checked = false;
            optQ3.Checked = false;
            optQ4.Checked = false;

            cn.Open();

            LoadQuestions(); // Load questions from database

            lblDate.Text = "Date: " + DateTime.Now.ToString("dd-MM-yyyy"); // Format as DD-MM-YYYY

            lblTimer.Text = "Time Left: 10:00"; // Set initial time display
            examTimer.Interval = 1000; // 1 second interval
            examTimer.Tick += examTimer_Tick; // Attach event
            examTimer.Start(); // Start countdown


            if (totalQuestions > 0)
            {
                DisplayQuestion(currentQuestionIndex); // Display the first question
            }
            else
            {
                MessageBox.Show("No questions available in the database!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearRadioButtons()
        {
            optQ1.Checked = false;
            optQ2.Checked = false;
            optQ3.Checked = false;
            optQ4.Checked = false;
        }

        private void RestorePreviousSelection(int index)
        {
            
        }

        private void btnnxt_Click(object sender, EventArgs e)
        {
            if (lblQno.Text != "10")
            {
                if (!optQ1.Checked && !optQ2.Checked && !optQ3.Checked && !optQ4.Checked)
                {
                    MessageBox.Show("Please select an answer before proceeding.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Stop execution until user selects an option
                }

                CheckAnswer(); // Check the selected answer

                if (currentQuestionIndex < totalQuestions - 1)
                {
                    currentQuestionIndex++;
                    DisplayQuestion(currentQuestionIndex);
                }
                else
                {
                    MessageBox.Show("No more questions!");
                }
            }
            else
            {
                MessageBox.Show("All Questions are Over Please End Exam", "Test");
            }
        }

        private void CheckAnswer()
        {
            string correctAnswer = questionsTable.Rows[currentQuestionIndex]["Correct_Ans"].ToString();
            string selectedAnswer = "";

            if (optQ1.Checked) selectedAnswer = optQ1.Text;
            if (optQ2.Checked) selectedAnswer = optQ2.Text;
            if (optQ3.Checked) selectedAnswer = optQ3.Text;
            if (optQ4.Checked) selectedAnswer = optQ4.Text;

            if (selectedAnswer == correctAnswer)
            {
                score++;
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to quit?", "Confirm Exit", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Your final score is:" + score);
                //Save Code
                string strsave = "insert into student_result values('"+ strStudentName +"','"+ lblSubjectName.Text+"',"+ score +",'"+ lblTimer.Text +"','"+ lblDate.Text +"')";
                OleDbCommand cmdsave = new OleDbCommand(strsave, cn);
                cmdsave.ExecuteNonQuery();
                MessageBox.Show("Result Save Successfully...", "Save");
                //End
                frmChoosingTopic ft = new frmChoosingTopic();
                ft.ShowDialog();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            
        }

        private void examTimer_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--; // Reduce time by 1 second
                int minutes = timeLeft / 60;
                int seconds = timeLeft % 60;
                lblTimer.Text = "Time Left: "+minutes+":"+seconds; // Format MM:SS
            }
            else
            {
                examTimer.Stop();
                MessageBox.Show("Time's up! The exam is over.", "Exam Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnQuit_Click(null, null); // Execute the End Exam button code
                //Application.Exit(); // Close the application
                frmChoosingTopic ft = new frmChoosingTopic();
                ft.ShowDialog();
            }
        }

        private void lblQuestion_Click(object sender, EventArgs e)
        {

        }

        private void lblQno_Click(object sender, EventArgs e)
        {

        }

        private void optQ1_CheckedChanged(object sender, EventArgs e)
        {

        }

    }
}
