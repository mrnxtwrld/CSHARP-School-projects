namespace Smoothie_StandApp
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
            this.label1 = new System.Windows.Forms.Label();
            this.MenucomboBox = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.AddBananabtn = new System.Windows.Forms.Button();
            this.MenuRESETbtn = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(184, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Choose a Smoothie";
            // 
            // MenucomboBox
            // 
            this.MenucomboBox.FormattingEnabled = true;
            this.MenucomboBox.Items.AddRange(new object[] {
            "Green Power ",
            "Berry Blast"});
            this.MenucomboBox.Location = new System.Drawing.Point(41, 48);
            this.MenucomboBox.Name = "MenucomboBox";
            this.MenucomboBox.Size = new System.Drawing.Size(637, 21);
            this.MenucomboBox.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.listBox1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(32, 96);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(646, 146);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ingredients";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 15;
            this.listBox1.Items.AddRange(new object[] {
            "Banana",
            "Spinach",
            "Oat Milk",
            " Honey"});
            this.listBox1.Location = new System.Drawing.Point(9, 18);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(631, 109);
            this.listBox1.TabIndex = 0;
            // 
            // AddBananabtn
            // 
            this.AddBananabtn.Location = new System.Drawing.Point(51, 372);
            this.AddBananabtn.Name = "AddBananabtn";
            this.AddBananabtn.Size = new System.Drawing.Size(117, 40);
            this.AddBananabtn.TabIndex = 3;
            this.AddBananabtn.Text = "Add Banana +30g";
            this.AddBananabtn.UseVisualStyleBackColor = true;
            this.AddBananabtn.Click += new System.EventHandler(this.AddBananabtn_Click);
            // 
            // MenuRESETbtn
            // 
            this.MenuRESETbtn.Location = new System.Drawing.Point(373, 372);
            this.MenuRESETbtn.Name = "MenuRESETbtn";
            this.MenuRESETbtn.Size = new System.Drawing.Size(122, 40);
            this.MenuRESETbtn.TabIndex = 4;
            this.MenuRESETbtn.Text = "Reset to Menu Recipe";
            this.MenuRESETbtn.UseVisualStyleBackColor = true;
            this.MenuRESETbtn.Click += new System.EventHandler(this.MenuRESETbtn_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(32, 291);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(554, 20);
            this.textBox1.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.MenuRESETbtn);
            this.Controls.Add(this.AddBananabtn);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.MenucomboBox);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Smoothie Stand";
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox MenucomboBox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button AddBananabtn;
        private System.Windows.Forms.Button MenuRESETbtn;
        private System.Windows.Forms.TextBox textBox1;
    }
}

