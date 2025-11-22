using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CybersecurityAwarenessbotGUI.Models;
using CybersecurityAwarenessbotGUI.Services;


namespace CybersecurityAwarenessbotGUI
{
    public partial class MainForm: Form
    {
        private TaskManager taskManager = new TaskManager();
        private QuizManager quizManager = new QuizManager();
        private NLPProcessor nlpProcessor = new NLPProcessor();
        private ActivityLogger activityLogger = new ActivityLogger();




        public MainForm()
        {
            InitializeComponent();
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            var task = new TaskItem
            {
                Title = txtTaskTitle.Text,
                Description = txtTaskDescription.Text,
                Reminder = dtpReminder.Value,
                IsCompleted = false
            };

            taskManager.AddTask(task);
            RefreshTaskList();
            ClearTaskInputs();
            activityLogger.Log($"Task created: {task.Title}");

        }

        private void btnCompleteTask_Click(object sender, EventArgs e)
        {
            if (lstTasks.SelectedItem is TaskItem selected)
            {
                taskManager.MarkAsCompleted(selected);
                RefreshTaskList();
                activityLogger.Log($"Task marked completed: {selected.Title}");

            }
        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            if (lstTasks.SelectedItem is TaskItem selected)
            {
                taskManager.DeleteTask(selected);
                RefreshTaskList();
                activityLogger.Log($"Task deleted: {selected.Title}");

            }
        }
        private void RefreshTaskList()
        {
            lstTasks.DataSource = null;
            lstTasks.DataSource = taskManager.Tasks;
        }

        private void ClearTaskInputs()
        {
            txtTaskTitle.Clear();
            txtTaskDescription.Clear();
            dtpReminder.Value = DateTime.Now;
        }

            private void LoadNextQuestion()
        {
            var question = quizManager.GetCurrentQuestion();
            if (question == null)
            {
                lblQuestion.Text = "Quiz completed!";
                lblFeedback.Text = $"Final Score: {quizManager.Score}/{quizManager.Questions.Count}";
                lblScoreDisplay.Text = "";
                btnSubmitAnswer.Enabled = false;
                rdoOption1.Visible = rdoOption2.Visible = rdoOption3.Visible = rdoOption4.Visible = false;
                return;
            }

            lblQuestion.Text = question.QuestionText;
            rdoOption1.Text = question.Options.Length > 0 ? question.Options[0] : "";
            rdoOption2.Text = question.Options.Length > 1 ? question.Options[1] : "";
            rdoOption3.Text = question.Options.Length > 2 ? question.Options[2] : "";
            rdoOption4.Text = question.Options.Length > 3 ? question.Options[3] : "";

            rdoOption1.Visible = question.Options.Length > 0;
            rdoOption2.Visible = question.Options.Length > 1;
            rdoOption3.Visible = question.Options.Length > 2;
            rdoOption4.Visible = question.Options.Length > 3;

            // Reset selection
            rdoOption1.Checked = false;
            rdoOption2.Checked = false;
            rdoOption3.Checked = false;
            rdoOption4.Checked = false;
        }

        private void btnSubmitAnswer_Click(object sender, EventArgs e)
        {
            var question = quizManager.Questions[quizManager.CurrentIndex];


            int selectedOption = -1;

            if (rdoOption1.Checked) selectedOption = 0;
            else if (rdoOption2.Checked) selectedOption = 1;
            else if (rdoOption3.Checked) selectedOption = 2;
            else if (rdoOption4.Checked) selectedOption = 3;

            if (selectedOption == -1)
            {
                MessageBox.Show("Please select an answer.");
                return;
            }

            bool correct = quizManager.SubmitAnswer(selectedOption);
            activityLogger.Log($"Quiz answered: {question.QuestionText} | Answer: {question.Options[selectedOption]} | Correct: {correct}");
lblFeedback.Text = correct ? "✅ Correct!" : $"❌ Incorrect. Correct answer: {quizManager.Questions[quizManager.CurrentIndex - 1].Options[quizManager.Questions[quizManager.CurrentIndex - 1].CorrectOptionIndex]}";
            lblScoreDisplay.Text = $"Score: {quizManager.Score}/{quizManager.CurrentIndex}";

            LoadNextQuestion();

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadNextQuestion();

            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
        }

         

        

        private void btnSend_Click(object sender, EventArgs e)
        {

            string userMessage = txtUserInput.Text.Trim();
            if (string.IsNullOrEmpty(userMessage)) return;

            AppendToChat("🧑 You: " + userMessage);

            string botResponse = nlpProcessor.GetResponse(userMessage);
            AppendToChat("🤖 Bot: " + botResponse);
            activityLogger.Log($"User asked: '{userMessage}' | Bot responded: '{botResponse}'");

            txtUserInput.Clear();
        }
        private void AppendToChat(string message)
        {
            rtbChatHistory.AppendText(message + Environment.NewLine + Environment.NewLine);
        }
        private void RefreshActivityLog()
        {
            lstActivityLog.DataSource = null;
            lstActivityLog.DataSource = activityLogger.GetRecentActivities();
        }

        private void btnShowMore_Click(object sender, EventArgs e)
        {
            activityLogger.ShowMore();
            RefreshActivityLog();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabLog)
            {
                RefreshActivityLog();
            }
        }
    }
}

