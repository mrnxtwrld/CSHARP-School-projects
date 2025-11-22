namespace CommunityLibraryApp
{
    partial class frmLoanReport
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblSelectMember = new System.Windows.Forms.Label();
            this.cmbMembers = new System.Windows.Forms.ComboBox();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.lstLoanTitles = new System.Windows.Forms.ListBox();
            this.dgvLoanDetails = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSelectMember
            // 
            this.lblSelectMember.AutoSize = true;
            this.lblSelectMember.Location = new System.Drawing.Point(83, 42);
            this.lblSelectMember.Name = "lblSelectMember";
            this.lblSelectMember.Size = new System.Drawing.Size(116, 20);
            this.lblSelectMember.TabIndex = 0;
            this.lblSelectMember.Text = "Select Member";
            // 
            // cmbMembers
            // 
            this.cmbMembers.FormattingEnabled = true;
            this.cmbMembers.Location = new System.Drawing.Point(334, 39);
            this.cmbMembers.Name = "cmbMembers";
            this.cmbMembers.Size = new System.Drawing.Size(121, 28);
            this.cmbMembers.TabIndex = 1;
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnGenerateReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateReport.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateReport.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnGenerateReport.Location = new System.Drawing.Point(576, 39);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(150, 41);
            this.btnGenerateReport.TabIndex = 2;
            this.btnGenerateReport.Text = "Generate Report";
            this.btnGenerateReport.UseVisualStyleBackColor = false;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            // 
            // lstLoanTitles
            // 
            this.lstLoanTitles.FormattingEnabled = true;
            this.lstLoanTitles.ItemHeight = 20;
            this.lstLoanTitles.Location = new System.Drawing.Point(87, 131);
            this.lstLoanTitles.Name = "lstLoanTitles";
            this.lstLoanTitles.Size = new System.Drawing.Size(120, 84);
            this.lstLoanTitles.TabIndex = 3;
            // 
            // dgvLoanDetails
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.dgvLoanDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLoanDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoanDetails.Location = new System.Drawing.Point(496, 157);
            this.dgvLoanDetails.Name = "dgvLoanDetails";
            this.dgvLoanDetails.RowHeadersWidth = 62;
            this.dgvLoanDetails.RowTemplate.Height = 28;
            this.dgvLoanDetails.Size = new System.Drawing.Size(240, 150);
            this.dgvLoanDetails.TabIndex = 4;
            // 
            // frmLoanReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvLoanDetails);
            this.Controls.Add(this.lstLoanTitles);
            this.Controls.Add(this.btnGenerateReport);
            this.Controls.Add(this.cmbMembers);
            this.Controls.Add(this.lblSelectMember);
            this.Name = "frmLoanReport";
            this.Text = "frmLoanReport";
            this.Load += new System.EventHandler(this.frmLoanReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoanDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSelectMember;
        private System.Windows.Forms.ComboBox cmbMembers;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.ListBox lstLoanTitles;
        private System.Windows.Forms.DataGridView dgvLoanDetails;
    }
}