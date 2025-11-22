namespace CyberSecurityChatbotGUI
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.chatBat = new System.Windows.Forms.TabPage();
            this.sendButton = new System.Windows.Forms.Button();
            this.chatInput = new System.Windows.Forms.TextBox();
            this.chatOutput = new System.Windows.Forms.RichTextBox();
            this.tasksTab = new System.Windows.Forms.TabPage();
            this.deleteTaskButton = new System.Windows.Forms.Button();
            this.completeTaskButton = new System.Windows.Forms.Button();
            this.addTaskButton = new System.Windows.Forms.Button();
            this.reminderDatePicker = new System.Windows.Forms.DateTimePicker();
            this.taskDescInput = new System.Windows.Forms.TextBox();
            this.taskTitleInput = new System.Windows.Forms.TextBox();
            this.tasksListBox = new System.Windows.Forms.ListBox();
            this.quizTab = new System.Windows.Forms.TabPage();
            this.quizQuestionLabel = new System.Windows.Forms.Label();
            this.quizOption1 = new System.Windows.Forms.RadioButton();
            this.quizOption2 = new System.Windows.Forms.RadioButton();
            this.quizOption3 = new System.Windows.Forms.RadioButton();
            this.quizOption4 = new System.Windows.Forms.RadioButton();
            this.submitAnswerButton = new System.Windows.Forms.Button();
            this.quizScoreLabel = new System.Windows.Forms.Label();
            this.startQuizButton = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.chatBat.SuspendLayout();
            this.tasksTab.SuspendLayout();
            this.quizTab.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(154, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(461, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cybersecurity Awareness Bot";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.chatBat);
            this.tabControl1.Controls.Add(this.tasksTab);
            this.tabControl1.Controls.Add(this.quizTab);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(968, 450);
            this.tabControl1.TabIndex = 1;
            // 
            // chatBat
            // 
            this.chatBat.Controls.Add(this.sendButton);
            this.chatBat.Controls.Add(this.chatInput);
            this.chatBat.Controls.Add(this.chatOutput);
            this.chatBat.Location = new System.Drawing.Point(4, 29);
            this.chatBat.Name = "chatBat";
            this.chatBat.Padding = new System.Windows.Forms.Padding(3);
            this.chatBat.Size = new System.Drawing.Size(960, 417);
            this.chatBat.TabIndex = 0;
            this.chatBat.Text = "Chat";
            this.chatBat.UseVisualStyleBackColor = true;
            // 
            // sendButton
            // 
            this.sendButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.sendButton.Location = new System.Drawing.Point(882, 99);
            this.sendButton.Name = "sendButton";
            this.sendButton.Size = new System.Drawing.Size(75, 255);
            this.sendButton.TabIndex = 2;
            this.sendButton.Text = "Send";
            this.sendButton.UseVisualStyleBackColor = true;
            this.sendButton.Click += new System.EventHandler(this.sendButton_Click);
            // 
            // chatInput
            // 
            this.chatInput.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.chatInput.Location = new System.Drawing.Point(3, 354);
            this.chatInput.Multiline = true;
            this.chatInput.Name = "chatInput";
            this.chatInput.Size = new System.Drawing.Size(954, 60);
            this.chatInput.TabIndex = 1;
            // 
            // chatOutput
            // 
            this.chatOutput.Dock = System.Windows.Forms.DockStyle.Top;
            this.chatOutput.Location = new System.Drawing.Point(3, 3);
            this.chatOutput.Name = "chatOutput";
            this.chatOutput.ReadOnly = true;
            this.chatOutput.Size = new System.Drawing.Size(954, 96);
            this.chatOutput.TabIndex = 0;
            this.chatOutput.Text = "";
            // 
            // tasksTab
            // 
            this.tasksTab.Controls.Add(this.deleteTaskButton);
            this.tasksTab.Controls.Add(this.completeTaskButton);
            this.tasksTab.Controls.Add(this.addTaskButton);
            this.tasksTab.Controls.Add(this.reminderDatePicker);
            this.tasksTab.Controls.Add(this.taskDescInput);
            this.tasksTab.Controls.Add(this.taskTitleInput);
            this.tasksTab.Controls.Add(this.tasksListBox);
            this.tasksTab.Location = new System.Drawing.Point(4, 29);
            this.tasksTab.Name = "tasksTab";
            this.tasksTab.Padding = new System.Windows.Forms.Padding(3);
            this.tasksTab.Size = new System.Drawing.Size(960, 417);
            this.tasksTab.TabIndex = 1;
            this.tasksTab.Text = "Tasks";
            this.tasksTab.UseVisualStyleBackColor = true;
            // 
            // deleteTaskButton
            // 
            this.deleteTaskButton.Location = new System.Drawing.Point(400, 270);
            this.deleteTaskButton.Name = "deleteTaskButton";
            this.deleteTaskButton.Size = new System.Drawing.Size(136, 23);
            this.deleteTaskButton.TabIndex = 6;
            this.deleteTaskButton.Text = "Delete Task";
            this.deleteTaskButton.UseVisualStyleBackColor = true;
            this.deleteTaskButton.Click += new System.EventHandler(this.deleteTaskButton_Click);
            // 
            // completeTaskButton
            // 
            this.completeTaskButton.Location = new System.Drawing.Point(400, 227);
            this.completeTaskButton.Name = "completeTaskButton";
            this.completeTaskButton.Size = new System.Drawing.Size(136, 23);
            this.completeTaskButton.TabIndex = 5;
            this.completeTaskButton.Text = "Mark Complete";
            this.completeTaskButton.UseVisualStyleBackColor = true;
            this.completeTaskButton.Click += new System.EventHandler(this.completeTaskButton_Click);
            // 
            // addTaskButton
            // 
            this.addTaskButton.Location = new System.Drawing.Point(400, 184);
            this.addTaskButton.Name = "addTaskButton";
            this.addTaskButton.Size = new System.Drawing.Size(136, 23);
            this.addTaskButton.TabIndex = 4;
            this.addTaskButton.Text = "Add Task";
            this.addTaskButton.UseVisualStyleBackColor = true;
            this.addTaskButton.Click += new System.EventHandler(this.addTaskButton_Click);
            // 
            // reminderDatePicker
            // 
            this.reminderDatePicker.Dock = System.Windows.Forms.DockStyle.Top;
            this.reminderDatePicker.Location = new System.Drawing.Point(3, 127);
            this.reminderDatePicker.Name = "reminderDatePicker";
            this.reminderDatePicker.ShowCheckBox = true;
            this.reminderDatePicker.Size = new System.Drawing.Size(954, 20);
            this.reminderDatePicker.TabIndex = 3;
            // 
            // taskDescInput
            // 
            this.taskDescInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.taskDescInput.Location = new System.Drawing.Point(3, 107);
            this.taskDescInput.Name = "taskDescInput";
            this.taskDescInput.Size = new System.Drawing.Size(954, 20);
            this.taskDescInput.TabIndex = 2;
            this.taskDescInput.Text = "Description";
            // 
            // taskTitleInput
            // 
            this.taskTitleInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.taskTitleInput.Location = new System.Drawing.Point(3, 87);
            this.taskTitleInput.Name = "taskTitleInput";
            this.taskTitleInput.Size = new System.Drawing.Size(954, 20);
            this.taskTitleInput.TabIndex = 1;
            this.taskTitleInput.Text = "Task Title";
            // 
            // tasksListBox
            // 
            this.tasksListBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.tasksListBox.FormattingEnabled = true;
            this.tasksListBox.ItemHeight = 20;
            this.tasksListBox.Location = new System.Drawing.Point(3, 3);
            this.tasksListBox.Name = "tasksListBox";
            this.tasksListBox.Size = new System.Drawing.Size(954, 84);
            this.tasksListBox.TabIndex = 0;
            this.tasksListBox.SelectedIndexChanged += new System.EventHandler(this.tasksListBox_SelectedIndexChanged);
            // 
            // quizTab
            // 
            this.quizTab.Controls.Add(this.startQuizButton);
            this.quizTab.Controls.Add(this.quizScoreLabel);
            this.quizTab.Controls.Add(this.submitAnswerButton);
            this.quizTab.Controls.Add(this.quizOption4);
            this.quizTab.Controls.Add(this.quizOption3);
            this.quizTab.Controls.Add(this.quizOption2);
            this.quizTab.Controls.Add(this.quizOption1);
            this.quizTab.Controls.Add(this.quizQuestionLabel);
            this.quizTab.Location = new System.Drawing.Point(4, 29);
            this.quizTab.Name = "quizTab";
            this.quizTab.Padding = new System.Windows.Forms.Padding(3);
            this.quizTab.Size = new System.Drawing.Size(960, 417);
            this.quizTab.TabIndex = 2;
            this.quizTab.Text = "Quiz";
            this.quizTab.UseVisualStyleBackColor = true;
            // 
            // quizQuestionLabel
            // 
            this.quizQuestionLabel.AutoSize = true;
            this.quizQuestionLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.quizQuestionLabel.Location = new System.Drawing.Point(3, 3);
            this.quizQuestionLabel.Name = "quizQuestionLabel";
            this.quizQuestionLabel.Size = new System.Drawing.Size(0, 13);
            this.quizQuestionLabel.TabIndex = 0;
            // 
            // quizOption1
            // 
            this.quizOption1.AutoSize = true;
            this.quizOption1.Dock = System.Windows.Forms.DockStyle.Top;
            this.quizOption1.Location = new System.Drawing.Point(3, 16);
            this.quizOption1.Name = "quizOption1";
            this.quizOption1.Size = new System.Drawing.Size(954, 20);
            this.quizOption1.TabIndex = 1;
            this.quizOption1.TabStop = true;
            this.quizOption1.UseVisualStyleBackColor = true;
            // 
            // quizOption2
            // 
            this.quizOption2.AutoSize = true;
            this.quizOption2.Dock = System.Windows.Forms.DockStyle.Top;
            this.quizOption2.Location = new System.Drawing.Point(3, 36);
            this.quizOption2.Name = "quizOption2";
            this.quizOption2.Size = new System.Drawing.Size(954, 20);
            this.quizOption2.TabIndex = 2;
            this.quizOption2.TabStop = true;
            this.quizOption2.UseVisualStyleBackColor = true;
            // 
            // quizOption3
            // 
            this.quizOption3.AutoSize = true;
            this.quizOption3.Dock = System.Windows.Forms.DockStyle.Top;
            this.quizOption3.Location = new System.Drawing.Point(3, 56);
            this.quizOption3.Name = "quizOption3";
            this.quizOption3.Size = new System.Drawing.Size(954, 20);
            this.quizOption3.TabIndex = 3;
            this.quizOption3.TabStop = true;
            this.quizOption3.UseVisualStyleBackColor = true;
            // 
            // quizOption4
            // 
            this.quizOption4.AutoSize = true;
            this.quizOption4.Dock = System.Windows.Forms.DockStyle.Top;
            this.quizOption4.Location = new System.Drawing.Point(3, 76);
            this.quizOption4.Name = "quizOption4";
            this.quizOption4.Size = new System.Drawing.Size(954, 20);
            this.quizOption4.TabIndex = 4;
            this.quizOption4.TabStop = true;
            this.quizOption4.UseVisualStyleBackColor = true;
            // 
            // submitAnswerButton
            // 
            this.submitAnswerButton.Enabled = false;
            this.submitAnswerButton.Location = new System.Drawing.Point(325, 121);
            this.submitAnswerButton.Name = "submitAnswerButton";
            this.submitAnswerButton.Size = new System.Drawing.Size(122, 23);
            this.submitAnswerButton.TabIndex = 5;
            this.submitAnswerButton.Text = "Submit Answer";
            this.submitAnswerButton.UseVisualStyleBackColor = true;
            this.submitAnswerButton.Click += new System.EventHandler(this.submitAnswerButton_Click);
            // 
            // quizScoreLabel
            // 
            this.quizScoreLabel.AutoSize = true;
            this.quizScoreLabel.Location = new System.Drawing.Point(352, 172);
            this.quizScoreLabel.Name = "quizScoreLabel";
            this.quizScoreLabel.Size = new System.Drawing.Size(58, 13);
            this.quizScoreLabel.TabIndex = 6;
            this.quizScoreLabel.Text = "Score: 0/0";
            // 
            // startQuizButton
            // 
            this.startQuizButton.Location = new System.Drawing.Point(325, 214);
            this.startQuizButton.Name = "startQuizButton";
            this.startQuizButton.Size = new System.Drawing.Size(122, 29);
            this.startQuizButton.TabIndex = 7;
            this.startQuizButton.Text = "Start Quiz";
            this.startQuizButton.UseVisualStyleBackColor = true;
            this.startQuizButton.Click += new System.EventHandler(this.startQuizButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(968, 450);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label1);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.chatBat.ResumeLayout(false);
            this.chatBat.PerformLayout();
            this.tasksTab.ResumeLayout(false);
            this.tasksTab.PerformLayout();
            this.quizTab.ResumeLayout(false);
            this.quizTab.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage chatBat;
        private System.Windows.Forms.TabPage tasksTab;
        private System.Windows.Forms.TabPage quizTab;
        private System.Windows.Forms.RichTextBox chatOutput;
        private System.Windows.Forms.TextBox chatInput;
        private System.Windows.Forms.Button sendButton;
        private System.Windows.Forms.TextBox taskTitleInput;
        private System.Windows.Forms.ListBox tasksListBox;
        private System.Windows.Forms.TextBox taskDescInput;
        private System.Windows.Forms.DateTimePicker reminderDatePicker;
        private System.Windows.Forms.Button deleteTaskButton;
        private System.Windows.Forms.Button completeTaskButton;
        private System.Windows.Forms.Button addTaskButton;
        private System.Windows.Forms.RadioButton quizOption4;
        private System.Windows.Forms.RadioButton quizOption3;
        private System.Windows.Forms.RadioButton quizOption2;
        private System.Windows.Forms.RadioButton quizOption1;
        private System.Windows.Forms.Label quizQuestionLabel;
        private System.Windows.Forms.Button submitAnswerButton;
        private System.Windows.Forms.Label quizScoreLabel;
        private System.Windows.Forms.Button startQuizButton;
    }
}

