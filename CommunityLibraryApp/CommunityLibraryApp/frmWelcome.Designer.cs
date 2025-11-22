namespace CommunityLibraryApp
{
    partial class frmWelcome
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
            this.btnRegisterMember = new System.Windows.Forms.Button();
            this.btnLendBook = new System.Windows.Forms.Button();
            this.btnLoanReport = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnRegisterMember
            // 
            this.btnRegisterMember.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnRegisterMember.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegisterMember.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegisterMember.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegisterMember.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRegisterMember.Location = new System.Drawing.Point(101, 91);
            this.btnRegisterMember.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRegisterMember.Name = "btnRegisterMember";
            this.btnRegisterMember.Size = new System.Drawing.Size(237, 61);
            this.btnRegisterMember.TabIndex = 0;
            this.btnRegisterMember.Text = "Register Member";
            this.btnRegisterMember.UseVisualStyleBackColor = false;
            this.btnRegisterMember.Click += new System.EventHandler(this.btnRegisterMember_Click);
            // 
            // btnLendBook
            // 
            this.btnLendBook.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnLendBook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLendBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLendBook.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLendBook.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLendBook.Location = new System.Drawing.Point(101, 227);
            this.btnLendBook.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnLendBook.Name = "btnLendBook";
            this.btnLendBook.Size = new System.Drawing.Size(237, 61);
            this.btnLendBook.TabIndex = 1;
            this.btnLendBook.Text = "Lend Book";
            this.btnLendBook.UseVisualStyleBackColor = false;
            this.btnLendBook.Click += new System.EventHandler(this.btnLendBook_Click);
            // 
            // btnLoanReport
            // 
            this.btnLoanReport.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnLoanReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoanReport.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoanReport.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLoanReport.Location = new System.Drawing.Point(101, 368);
            this.btnLoanReport.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnLoanReport.Name = "btnLoanReport";
            this.btnLoanReport.Size = new System.Drawing.Size(237, 61);
            this.btnLoanReport.TabIndex = 2;
            this.btnLoanReport.Text = "Loan Report";
            this.btnLoanReport.UseVisualStyleBackColor = false;
            this.btnLoanReport.Click += new System.EventHandler(this.btnLoanReport_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnExit.Location = new System.Drawing.Point(101, 502);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(237, 61);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // frmWelcome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1186, 720);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnLoanReport);
            this.Controls.Add(this.btnLendBook);
            this.Controls.Add(this.btnRegisterMember);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmWelcome";
            this.Text = "frmWelcome";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnRegisterMember;
        private System.Windows.Forms.Button btnLendBook;
        private System.Windows.Forms.Button btnLoanReport;
        private System.Windows.Forms.Button btnExit;
    }
}