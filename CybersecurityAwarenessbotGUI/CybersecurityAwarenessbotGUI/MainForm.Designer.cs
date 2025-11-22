namespace CybersecurityAwarenessbotGUI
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnDeleteTask = new System.Windows.Forms.Button();
            this.btnCompleteTask = new System.Windows.Forms.Button();
            this.lstTasks = new System.Windows.Forms.ListBox();
            this.btnAddTask = new System.Windows.Forms.Button();
            this.dtpReminder = new System.Windows.Forms.DateTimePicker();
            this.txtTaskDescription = new System.Windows.Forms.TextBox();
            this.txtTaskTitle = new System.Windows.Forms.TextBox();
            this.tabQuiz = new System.Windows.Forms.TabPage();
            this.lblScoreDisplay = new System.Windows.Forms.Label();
            this.lblFeedback = new System.Windows.Forms.Label();
            this.btnSubmitAnswer = new System.Windows.Forms.Button();
            this.rdoOption4 = new System.Windows.Forms.RadioButton();
            this.rdoOption3 = new System.Windows.Forms.RadioButton();
            this.rdoOption2 = new System.Windows.Forms.RadioButton();
            this.rdoOption1 = new System.Windows.Forms.RadioButton();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.tabChat = new System.Windows.Forms.TabPage();
            this.tabLog = new System.Windows.Forms.TabPage();
            this.rtbChatHistory = new System.Windows.Forms.RichTextBox();
            this.txtUserInput = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.lstActivityLog = new System.Windows.Forms.ListBox();
            this.btnShowMore = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabQuiz.SuspendLayout();
            this.tabChat.SuspendLayout();
            this.tabLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabQuiz);
            this.tabControl1.Controls.Add(this.tabChat);
            this.tabControl1.Controls.Add(this.tabLog);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(978, 630);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.lblTitle);
            this.tabPage1.Controls.Add(this.btnDeleteTask);
            this.tabPage1.Controls.Add(this.btnCompleteTask);
            this.tabPage1.Controls.Add(this.lstTasks);
            this.tabPage1.Controls.Add(this.btnAddTask);
            this.tabPage1.Controls.Add(this.dtpReminder);
            this.tabPage1.Controls.Add(this.txtTaskDescription);
            this.tabPage1.Controls.Add(this.txtTaskTitle);
            this.tabPage1.Location = new System.Drawing.Point(4, 37);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage1.Size = new System.Drawing.Size(970, 589);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Tasks";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(65, 188);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 28);
            this.label2.TabIndex = 9;
            this.label2.Text = "Reminder";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(65, 116);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 28);
            this.label1.TabIndex = 8;
            this.label1.Text = "Description";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitle.Location = new System.Drawing.Point(90, 24);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(49, 28);
            this.lblTitle.TabIndex = 7;
            this.lblTitle.Text = "Title";
            // 
            // btnDeleteTask
            // 
            this.btnDeleteTask.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnDeleteTask.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteTask.Location = new System.Drawing.Point(51, 538);
            this.btnDeleteTask.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDeleteTask.Name = "btnDeleteTask";
            this.btnDeleteTask.Size = new System.Drawing.Size(199, 38);
            this.btnDeleteTask.TabIndex = 6;
            this.btnDeleteTask.Text = "Delete Task";
            this.btnDeleteTask.UseVisualStyleBackColor = false;
            this.btnDeleteTask.Click += new System.EventHandler(this.btnDeleteTask_Click);
            // 
            // btnCompleteTask
            // 
            this.btnCompleteTask.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnCompleteTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompleteTask.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCompleteTask.Location = new System.Drawing.Point(51, 482);
            this.btnCompleteTask.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCompleteTask.Name = "btnCompleteTask";
            this.btnCompleteTask.Size = new System.Drawing.Size(199, 32);
            this.btnCompleteTask.TabIndex = 5;
            this.btnCompleteTask.Text = "Mark as Completed";
            this.btnCompleteTask.UseVisualStyleBackColor = false;
            this.btnCompleteTask.Click += new System.EventHandler(this.btnCompleteTask_Click);
            // 
            // lstTasks
            // 
            this.lstTasks.FormattingEnabled = true;
            this.lstTasks.ItemHeight = 28;
            this.lstTasks.Location = new System.Drawing.Point(51, 336);
            this.lstTasks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lstTasks.Name = "lstTasks";
            this.lstTasks.Size = new System.Drawing.Size(415, 116);
            this.lstTasks.TabIndex = 4;
            // 
            // btnAddTask
            // 
            this.btnAddTask.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnAddTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTask.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddTask.Location = new System.Drawing.Point(51, 276);
            this.btnAddTask.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddTask.Name = "btnAddTask";
            this.btnAddTask.Size = new System.Drawing.Size(136, 32);
            this.btnAddTask.TabIndex = 3;
            this.btnAddTask.Text = "Add Task";
            this.btnAddTask.UseVisualStyleBackColor = false;
            this.btnAddTask.Click += new System.EventHandler(this.btnAddTask_Click);
            // 
            // dtpReminder
            // 
            this.dtpReminder.Location = new System.Drawing.Point(51, 220);
            this.dtpReminder.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpReminder.Name = "dtpReminder";
            this.dtpReminder.Size = new System.Drawing.Size(244, 34);
            this.dtpReminder.TabIndex = 2;
            // 
            // txtTaskDescription
            // 
            this.txtTaskDescription.Location = new System.Drawing.Point(51, 148);
            this.txtTaskDescription.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTaskDescription.Multiline = true;
            this.txtTaskDescription.Name = "txtTaskDescription";
            this.txtTaskDescription.Size = new System.Drawing.Size(174, 33);
            this.txtTaskDescription.TabIndex = 1;
            // 
            // txtTaskTitle
            // 
            this.txtTaskTitle.Location = new System.Drawing.Point(51, 69);
            this.txtTaskTitle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTaskTitle.Name = "txtTaskTitle";
            this.txtTaskTitle.Size = new System.Drawing.Size(174, 34);
            this.txtTaskTitle.TabIndex = 0;
            // 
            // tabQuiz
            // 
            this.tabQuiz.BackColor = System.Drawing.Color.White;
            this.tabQuiz.Controls.Add(this.lblScoreDisplay);
            this.tabQuiz.Controls.Add(this.lblFeedback);
            this.tabQuiz.Controls.Add(this.btnSubmitAnswer);
            this.tabQuiz.Controls.Add(this.rdoOption4);
            this.tabQuiz.Controls.Add(this.rdoOption3);
            this.tabQuiz.Controls.Add(this.rdoOption2);
            this.tabQuiz.Controls.Add(this.rdoOption1);
            this.tabQuiz.Controls.Add(this.lblQuestion);
            this.tabQuiz.Location = new System.Drawing.Point(4, 37);
            this.tabQuiz.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabQuiz.Name = "tabQuiz";
            this.tabQuiz.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabQuiz.Size = new System.Drawing.Size(970, 589);
            this.tabQuiz.TabIndex = 1;
            this.tabQuiz.Text = "Quiz";
            // 
            // lblScoreDisplay
            // 
            this.lblScoreDisplay.AutoSize = true;
            this.lblScoreDisplay.ForeColor = System.Drawing.Color.DimGray;
            this.lblScoreDisplay.Location = new System.Drawing.Point(79, 491);
            this.lblScoreDisplay.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblScoreDisplay.Name = "lblScoreDisplay";
            this.lblScoreDisplay.Size = new System.Drawing.Size(100, 28);
            this.lblScoreDisplay.TabIndex = 7;
            this.lblScoreDisplay.Text = "Score: 0/0";
            // 
            // lblFeedback
            // 
            this.lblFeedback.AutoSize = true;
            this.lblFeedback.Location = new System.Drawing.Point(79, 438);
            this.lblFeedback.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFeedback.Name = "lblFeedback";
            this.lblFeedback.Size = new System.Drawing.Size(17, 28);
            this.lblFeedback.TabIndex = 6;
            this.lblFeedback.Text = " ";
            // 
            // btnSubmitAnswer
            // 
            this.btnSubmitAnswer.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F);
            this.btnSubmitAnswer.Location = new System.Drawing.Point(35, 342);
            this.btnSubmitAnswer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSubmitAnswer.Name = "btnSubmitAnswer";
            this.btnSubmitAnswer.Size = new System.Drawing.Size(164, 56);
            this.btnSubmitAnswer.TabIndex = 5;
            this.btnSubmitAnswer.Text = "Submit Answer";
            this.btnSubmitAnswer.UseVisualStyleBackColor = true;
            this.btnSubmitAnswer.Click += new System.EventHandler(this.btnSubmitAnswer_Click);
            // 
            // rdoOption4
            // 
            this.rdoOption4.AutoSize = true;
            this.rdoOption4.Location = new System.Drawing.Point(35, 284);
            this.rdoOption4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdoOption4.Name = "rdoOption4";
            this.rdoOption4.Size = new System.Drawing.Size(115, 32);
            this.rdoOption4.TabIndex = 4;
            this.rdoOption4.TabStop = true;
            this.rdoOption4.Text = "Option 4";
            this.rdoOption4.UseVisualStyleBackColor = true;
            // 
            // rdoOption3
            // 
            this.rdoOption3.AutoSize = true;
            this.rdoOption3.Location = new System.Drawing.Point(35, 224);
            this.rdoOption3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdoOption3.Name = "rdoOption3";
            this.rdoOption3.Size = new System.Drawing.Size(115, 32);
            this.rdoOption3.TabIndex = 3;
            this.rdoOption3.TabStop = true;
            this.rdoOption3.Text = "Option 3";
            this.rdoOption3.UseVisualStyleBackColor = true;
            // 
            // rdoOption2
            // 
            this.rdoOption2.AutoSize = true;
            this.rdoOption2.Location = new System.Drawing.Point(35, 165);
            this.rdoOption2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdoOption2.Name = "rdoOption2";
            this.rdoOption2.Size = new System.Drawing.Size(115, 32);
            this.rdoOption2.TabIndex = 2;
            this.rdoOption2.TabStop = true;
            this.rdoOption2.Text = "Option 2";
            this.rdoOption2.UseVisualStyleBackColor = true;
            // 
            // rdoOption1
            // 
            this.rdoOption1.AutoSize = true;
            this.rdoOption1.Location = new System.Drawing.Point(35, 102);
            this.rdoOption1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdoOption1.Name = "rdoOption1";
            this.rdoOption1.Size = new System.Drawing.Size(115, 32);
            this.rdoOption1.TabIndex = 1;
            this.rdoOption1.TabStop = true;
            this.rdoOption1.Text = "Option 1";
            this.rdoOption1.UseVisualStyleBackColor = true;
            // 
            // lblQuestion
            // 
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestion.Location = new System.Drawing.Point(29, 32);
            this.lblQuestion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(20, 29);
            this.lblQuestion.TabIndex = 0;
            this.lblQuestion.Text = " ";
            // 
            // tabChat
            // 
            this.tabChat.BackColor = System.Drawing.Color.White;
            this.tabChat.Controls.Add(this.btnSend);
            this.tabChat.Controls.Add(this.txtUserInput);
            this.tabChat.Controls.Add(this.rtbChatHistory);
            this.tabChat.Location = new System.Drawing.Point(4, 37);
            this.tabChat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabChat.Name = "tabChat";
            this.tabChat.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabChat.Size = new System.Drawing.Size(970, 589);
            this.tabChat.TabIndex = 2;
            this.tabChat.Text = "Chatbot";
            // 
            // tabLog
            // 
            this.tabLog.BackColor = System.Drawing.Color.White;
            this.tabLog.Controls.Add(this.btnShowMore);
            this.tabLog.Controls.Add(this.lstActivityLog);
            this.tabLog.Location = new System.Drawing.Point(4, 37);
            this.tabLog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabLog.Name = "tabLog";
            this.tabLog.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabLog.Size = new System.Drawing.Size(970, 589);
            this.tabLog.TabIndex = 3;
            this.tabLog.Text = "Activity Log";
            // 
            // rtbChatHistory
            // 
            this.rtbChatHistory.BackColor = System.Drawing.Color.AliceBlue;
            this.rtbChatHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbChatHistory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rtbChatHistory.Location = new System.Drawing.Point(22, 45);
            this.rtbChatHistory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rtbChatHistory.Name = "rtbChatHistory";
            this.rtbChatHistory.ReadOnly = true;
            this.rtbChatHistory.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbChatHistory.Size = new System.Drawing.Size(917, 290);
            this.rtbChatHistory.TabIndex = 0;
            this.rtbChatHistory.Text = "";
            // 
            // txtUserInput
            // 
            this.txtUserInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtUserInput.Location = new System.Drawing.Point(22, 389);
            this.txtUserInput.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtUserInput.Name = "txtUserInput";
            this.txtUserInput.Size = new System.Drawing.Size(307, 30);
            this.txtUserInput.TabIndex = 1;
            this.txtUserInput.Text = "Ask Something";
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSend.Location = new System.Drawing.Point(651, 371);
            this.btnSend.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(163, 60);
            this.btnSend.TabIndex = 2;
            this.btnSend.Text = "Send";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // lstActivityLog
            // 
            this.lstActivityLog.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lstActivityLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstActivityLog.Dock = System.Windows.Forms.DockStyle.Top;
            this.lstActivityLog.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstActivityLog.FormattingEnabled = true;
            this.lstActivityLog.ItemHeight = 25;
            this.lstActivityLog.Location = new System.Drawing.Point(4, 4);
            this.lstActivityLog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lstActivityLog.Name = "lstActivityLog";
            this.lstActivityLog.Size = new System.Drawing.Size(962, 227);
            this.lstActivityLog.TabIndex = 0;
            // 
            // btnShowMore
            // 
            this.btnShowMore.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnShowMore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowMore.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowMore.Location = new System.Drawing.Point(361, 290);
            this.btnShowMore.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnShowMore.Name = "btnShowMore";
            this.btnShowMore.Size = new System.Drawing.Size(167, 50);
            this.btnShowMore.TabIndex = 1;
            this.btnShowMore.Text = "Show More";
            this.btnShowMore.UseVisualStyleBackColor = false;
            this.btnShowMore.Click += new System.EventHandler(this.btnShowMore_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 630);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "CyberAwarenessBot GUI";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabQuiz.ResumeLayout(false);
            this.tabQuiz.PerformLayout();
            this.tabChat.ResumeLayout(false);
            this.tabChat.PerformLayout();
            this.tabLog.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabQuiz;
        private System.Windows.Forms.TabPage tabChat;
        private System.Windows.Forms.TabPage tabLog;
        private System.Windows.Forms.Button btnAddTask;
        private System.Windows.Forms.DateTimePicker dtpReminder;
        private System.Windows.Forms.TextBox txtTaskDescription;
        private System.Windows.Forms.TextBox txtTaskTitle;
        private System.Windows.Forms.Button btnDeleteTask;
        private System.Windows.Forms.Button btnCompleteTask;
        private System.Windows.Forms.ListBox lstTasks;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.RadioButton rdoOption3;
        private System.Windows.Forms.RadioButton rdoOption2;
        private System.Windows.Forms.RadioButton rdoOption1;
        private System.Windows.Forms.Button btnSubmitAnswer;
        private System.Windows.Forms.RadioButton rdoOption4;
        private System.Windows.Forms.Label lblScoreDisplay;
        private System.Windows.Forms.Label lblFeedback;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtUserInput;
        private System.Windows.Forms.RichTextBox rtbChatHistory;
        private System.Windows.Forms.Button btnShowMore;
        private System.Windows.Forms.ListBox lstActivityLog;
    }
}

