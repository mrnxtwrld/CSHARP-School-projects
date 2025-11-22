using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CyberSecurityChatbotGUI
{
    public partial class MainForm: Form
    {
        private TaskManager taskManager = new TaskManager();
        private QuizManager quizManager = new QuizManager();
        private NLPSimulator nlpSimulator = new NLPSimulator();
        private ActivityLogger activityLogger = new ActivityLogger();

        // Add these controls to your form (via designer or code)
        private TabControl mainTabControl;
        private TabPage chatTab;
        private TabPage tasksTab;
        private TabPage quizTab;

        // Chat tab controls (from previous parts)
        private TextBox chatInput;
        private RichTextBox chatOutput;
        private Button sendButton;

        // Tasks tab controls
        private ListBox tasksListBox;
        private TextBox taskTitleInput;
        private TextBox taskDescInput;
        private DateTimePicker reminderDatePicker;
        private Button addTaskButton;
        private Button completeTaskButton;
        private Button deleteTaskButton;

        // Quiz tab controls
        private Label quizQuestionLabel;
        private RadioButton[] quizOptions;
        private Button submitAnswerButton;
        private Label quizScoreLabel;
        private Button startQuizButton;
        public MainForm()
        {
            InitializeComponent();
        }
        private void InitializeCustomComponents()
        {
            // Set up tabs
            mainTabControl = new TabControl { Dock = DockStyle.Fill };

            chatTab = new TabPage("Chat");
            tasksTab = new TabPage("Tasks");
            quizTab = new TabPage("Quiz");

            mainTabControl.TabPages.Add(chatTab);
            mainTabControl.TabPages.Add(tasksTab);
            mainTabControl.TabPages.Add(quizTab);

            this.Controls.Add(mainTabControl);

            // Initialize chat tab (from previous parts)
            InitializeChatTab();

            // Initialize tasks tab
            InitializeTasksTab();

            // Initialize quiz tab
            InitializeQuizTab();
        }

        private void InitializeTasksTab()
        {
            tasksListBox = new ListBox { Dock = DockStyle.Top, Height = 200 };
            taskTitleInput = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Task title" };
            taskDescInput = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Description" };
            reminderDatePicker = new DateTimePicker { Dock = DockStyle.Top, Format = DateTimePickerFormat.Short };
            addTaskButton = new Button { Dock = DockStyle.Top, Text = "Add Task" };
            completeTaskButton = new Button { Dock = DockStyle.Top, Text = "Mark Complete" };
            deleteTaskButton = new Button { Dock = DockStyle.Top, Text = "Delete Task" };

            addTaskButton.Click += AddTaskButton_Click;
            completeTaskButton.Click += CompleteTaskButton_Click;
            deleteTaskButton.Click += DeleteTaskButton_Click;

            tasksTab.Controls.AddRange(new Control[] {
            deleteTaskButton,
            completeTaskButton,
            addTaskButton,
            reminderDatePicker,
            taskDescInput,
            taskTitleInput,
            tasksListBox
        });

            UpdateTasksList();
        }
        private void InitializeQuizTab()
        {
            quizQuestionLabel = new Label { Dock = DockStyle.Top, AutoSize = true };
            quizOptions = new RadioButton[4];
            for (int i = 0; i < 4; i++)
            {
                quizOptions[i] = new RadioButton { Dock = DockStyle.Top, AutoSize = true };
            }

            submitAnswerButton = new Button { Dock = DockStyle.Top, Text = "Submit Answer", Enabled = false };
            quizScoreLabel = new Label { Dock = DockStyle.Top, AutoSize = true };
            startQuizButton = new Button { Dock = DockStyle.Top, Text = "Start Quiz" };

            submitAnswerButton.Click += SubmitAnswerButton_Click;
            startQuizButton.Click += StartQuizButton_Click;
            quizTab.Controls.AddRange(new Control[] {
            quizScoreLabel,
            submitAnswerButton,
            quizOptions[3],
            quizOptions[2],
            quizOptions[1],
            quizOptions[0],
            quizQuestionLabel,
            startQuizButton
        });
        }



        private void sendButton_Click(object sender, EventArgs e)
        {
            string input = chatInput.Text.Trim();
            if (string.IsNullOrEmpty(input)) return;

            AddMessage("You: " + input, Color.Blue);
            chatInput.Clear();

            // Process with NLP
            var (intent, entities) = nlpSimulator.ProcessInput(input);

            string response = "";

            switch (intent)
            {
                case "add_task":
                    if (entities.ContainsKey("title"))
                    {
                        taskManager.AddTask(entities["title"], entities.GetValueOrDefault("description", ""));
                        response = $"Task added: '{entities["title"]}'";
                        activityLogger.LogActivity($"Task added via chat: {entities["title"]}");
                    }
                    else
                    {
                        response = "Please specify a task title. Example: 'Add task to update my passwords'";
                    }
                    break;

                case "set_reminder":
                    if (entities.ContainsKey("title"))
                    {
                        DateTime? reminderDate = entities.ContainsKey("reminder_date") ?
                            DateTime.Parse(entities["reminder_date"]) : (DateTime?)null;

                        taskManager.AddTask(entities["title"], entities.GetValueOrDefault("description", ""), reminderDate);
                        response = reminderDate.HasValue ?
                            $"Reminder set for '{entities["title"]}' on {reminderDate.Value.ToShortDateString()}" :
                            $"Task added: '{entities["title"]}' (no reminder set)";

                        activityLogger.LogActivity($"Reminder set via chat: {entities["title"]}");
                    }
                    else
                    {
                        response = "Please specify what to remind you about. Example: 'Remind me to check my privacy settings tomorrow'";
                    }
                    break;

                case "start_quiz":
                    mainTabControl.SelectedTab = quizTab;
                    StartQuizButton_Click(null, null);
                    response = "Starting the cybersecurity quiz! Switch to the Quiz tab to participate.";
                    break;

                case "show_activity":
                    var activities = activityLogger.GetRecentActivities();
                    response = "Recent activities:\n" + string.Join("\n", activities);
                    break;
            }
        }

        private void addTaskButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(taskTitleInput.Text))
            {
                taskManager.AddTask(
                    taskTitleInput.Text,
                    taskDescInput.Text,
                    reminderDatePicker.Checked ? reminderDatePicker.Value : (DateTime?)null
                );

                activityLogger.LogActivity($"Task added: {taskTitleInput.Text}");
                UpdateTasksList();

                taskTitleInput.Clear();
                taskDescInput.Clear();
                reminderDatePicker.Checked = false;
            }
        }

        private void completeTaskButton_Click(object sender, EventArgs e)
        {

        }

        private void deleteTaskButton_Click(object sender, EventArgs e)
        {

        }

        private void tasksListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void submitAnswerButton_Click(object sender, EventArgs e)
        {

        }

        private void startQuizButton_Click(object sender, EventArgs e)
        {

        }
    }
}
