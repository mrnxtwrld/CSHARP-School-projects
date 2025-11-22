namespace Mini_Task_Manager_App
{
    partial class Form1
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
            this.Srhlbl = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.CLMProcessName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClmPID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClmMemory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtBoxStartProcess = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // Srhlbl
            // 
            this.Srhlbl.AutoSize = true;
            this.Srhlbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.Srhlbl.Location = new System.Drawing.Point(44, 27);
            this.Srhlbl.Name = "Srhlbl";
            this.Srhlbl.Size = new System.Drawing.Size(66, 20);
            this.Srhlbl.TabIndex = 0;
            this.Srhlbl.Text = "Search";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(126, 27);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(100, 20);
            this.txtSearch.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(268, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Start Process:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(0, 0);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 7;
            // 
            // btnStart
            // 
            this.btnStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.btnStart.Location = new System.Drawing.Point(576, 27);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(113, 29);
            this.btnStart.TabIndex = 4;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.btnRefresh.Location = new System.Drawing.Point(730, 27);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(99, 29);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CLMProcessName,
            this.ClmPID,
            this.ClmMemory});
            this.dataGridView1.Location = new System.Drawing.Point(48, 109);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.Size = new System.Drawing.Size(508, 414);
            this.dataGridView1.TabIndex = 6;
            // 
            // CLMProcessName
            // 
            this.CLMProcessName.HeaderText = "Process Name";
            this.CLMProcessName.MinimumWidth = 8;
            this.CLMProcessName.Name = "CLMProcessName";
            this.CLMProcessName.ReadOnly = true;
            this.CLMProcessName.Width = 150;
            // 
            // ClmPID
            // 
            this.ClmPID.HeaderText = "PID";
            this.ClmPID.MinimumWidth = 8;
            this.ClmPID.Name = "ClmPID";
            this.ClmPID.ReadOnly = true;
            this.ClmPID.Width = 150;
            // 
            // ClmMemory
            // 
            this.ClmMemory.HeaderText = "Memory(MB)";
            this.ClmMemory.MinimumWidth = 8;
            this.ClmMemory.Name = "ClmMemory";
            this.ClmMemory.ReadOnly = true;
            this.ClmMemory.Width = 150;
            // 
            // txtBoxStartProcess
            // 
            this.txtBoxStartProcess.Location = new System.Drawing.Point(398, 33);
            this.txtBoxStartProcess.Name = "txtBoxStartProcess";
            this.txtBoxStartProcess.Size = new System.Drawing.Size(100, 20);
            this.txtBoxStartProcess.TabIndex = 8;
            this.txtBoxStartProcess.TextChanged += new System.EventHandler(this.txtBoxStartProcess_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1037, 608);
            this.Controls.Add(this.txtBoxStartProcess);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.Srhlbl);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Srhlbl;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn CLMProcessName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClmPID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClmMemory;
        private System.Windows.Forms.TextBox txtBoxStartProcess;
    }
}

